using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteIssueTracker.Api.Data;
using SiteIssueTracker.Api.Domain;
using SiteIssueTracker.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace SiteIssueTracker.Api.Controllers;

/// <summary>Punch-list issues.</summary>
[ApiController]
[Route("api/v1/issues")]
public sealed class IssuesController(AppDbContext db, TimeProvider clock) : ControllerBase
{
    /// <summary>Lists all issues, newest first.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<IssueDto>> List(CancellationToken cancellationToken) =>
        await db.Issues
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new IssueDto(i.Id, i.Title, i.Location, i.Status, i.CreatedBy, i.CreatedAt, i.UpdatedAt))
            .ToListAsync(cancellationToken);

    [HttpGet("api/v1/issues/{id}")]
    [ProducesResponseType<IssueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IssueDto>> Get(int id, CancellationToken cancellationToken)
    {
        var issue = await db.Issues
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        return issue is null ? NotFound() : Ok(ToDto(issue));
    }

    /// <summary>Logs a new issue. It starts Open.</summary>
    /// <response code="201">Created.</response>
    /// <response code="400">The request failed validation.</response>
    [HttpPost]
    [Authorize(Policy = Policies.CanEdit)]
    [ProducesResponseType<IssueDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IssueDto>> Create(CreateIssueRequest request, CancellationToken cancellationToken)
    {
        var issue = new Issue(request.Title, request.Location, User.Identity?.Name ?? "unknown", clock.GetUtcNow());
        db.Issues.Add(issue);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/v1/issues/{issue.Id}", ToDto(issue));
    }

    /// <summary>Moves an issue to a new status, if the workflow allows it.</summary>
    /// <response code="200">The updated issue.</response>
    /// <response code="404">No issue has that id.</response>
    /// <response code="422">That move is not allowed from the current status.</response>
    [HttpPatch("{id:int}/status")]
    [Authorize(Policy = Policies.CanEdit)]
    [ProducesResponseType<IssueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<IssueDto>> ChangeStatus(int id, ChangeStatusRequest request, CancellationToken cancellationToken)
    {
        var issue = await db.Issues.FindAsync([id], cancellationToken);
        if (issue is null)
        {
            return NotFound();
        }

        try
        {
            issue.ChangeStatus(request.Status!.Value, clock.GetUtcNow());
        }
        catch (DomainRuleException ex)
        {
            return Problem(title: "The request breaks a business rule.", detail: ex.Message, statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(issue));
    }

    private static IssueDto ToDto(Issue i) =>
        new(i.Id, i.Title, i.Location, i.Status, i.CreatedBy, i.CreatedAt, i.UpdatedAt);
}