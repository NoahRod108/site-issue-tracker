using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SiteIssueTracker.Contracts;

// <summary>
// Represents the status of an issue.
// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<IssueStatus>))]
public enum IssueStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Closed = 3
}

// <summary>
// Represents a DTO (Data Transfer Object) for an issue.
// </summary>
public sealed record IssueDto(
    int Id,
    string Title,
    string? Location,
    IssueStatus Status,
    string CreatedBy,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdateAt);

// <summary>
// Represents a request to create a new issue.
// </summary>
public sealed class CreateIssueRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Location { get; set; }
}

// <summary>
// Represents a request to change the status of an issue.
// </summary>
public sealed class ChangeStatusRequest
{
    [Required]
    public IssueStatus? Status { get; set; }
}

// <summary>
// Represents a row in the status summary.
// </summary>
public sealed class StatusSummaryRow
{
    public string Status { get; init; } = string.Empty;

    public int IssueCount { get; init; }
}