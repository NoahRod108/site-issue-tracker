using SiteIssueTracker.Contracts;

namespace SiteIssueTracker.Api.Domain;

public sealed class DomainRuleException(string message) : Exception(message);

public sealed class Issue
{
    // Create rule list for the issue status
    private static readonly Dictionary<IssueStatus, IssueStatus[]> AllowedMoves = new()
    {
        [IssueStatus.Open] = [IssueStatus.InProgress, IssueStatus.Resolved],
        [IssueStatus.InProgress] = [IssueStatus.Open, IssueStatus.Resolved],
        [IssueStatus.Resolved] = [IssueStatus.InProgress, IssueStatus.Closed],
        [IssueStatus.Closed] = [],
    };

    private Issue()
    {
    }

    // Issue constructor that takes title, location, createdBy, and now as parameters
    public Issue(string title, string? location, string createdBy, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(createdBy);

        Title = title.Trim();
        Location = location?.Trim();
        CreatedBy = createdBy;
        Status = IssueStatus.Open;
        CreatedAt = now;
        UpdatedAt = now;
    }

    // Properties for the Issue class
    public int Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Location { get; private set; }

    public IssueStatus Status { get; private set; }

    public string CreatedBy { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    // Method to change the status of the issue
    public void ChangeStatus(IssueStatus newStatus, DateTimeOffset now)
    {
        if (newStatus == Status)
        {
            return;
        }

        if (!AllowedMoves[Status].Contains(newStatus))
        {
            throw new DomainRuleException($"An issue cannot move from {Status} to {newStatus}.");
        }

        Status = newStatus;
        UpdatedAt = now;
    }
}