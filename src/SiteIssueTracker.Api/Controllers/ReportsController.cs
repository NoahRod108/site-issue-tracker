using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteIssueTracker.Api.Data;
using SiteIssueTracker.Contracts;

namespace SiteIssueTracker.Api.Controllers;

/// <summary>Reports backed by stored procedures.</summary>
[ApiController]
[Route("api/v1/reports")]
public sealed class ReportsController(AppDbContext db) : ControllerBase
{
    /// <summary>How many issues are in each status.</summary>
    [HttpGet("status-summary")]
    public async Task<IReadOnlyList<StatusSummaryRow>> StatusSummary(CancellationToken cancellationToken) =>
        await db.Database
            .SqlQuery<StatusSummaryRow>($"EXEC dbo.usp_GetIssueStatusSummary")
            .ToListAsync(cancellationToken);
}