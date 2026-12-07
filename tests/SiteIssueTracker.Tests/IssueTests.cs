using SiteIssueTracker.Api.Domain;
using SiteIssueTracker.Contracts;

namespace SiteIssueTracker.Tests;

public sealed class  IssueTests
{
    // The time of the first issue.
    private static readonly DateTimeOffset T0 = new(2026, 12, 6, 9, 0, 0 , TimeSpan.Zero);

    // Creates a new issue with the default values.
    private static Issue NewIssue() => new("Tool replacement", "Workshop", "User1", T0);

    // Creates a new issue with the default values and a specific status.
    [Fact]
    public void NewIssueOpen()
    {
        Assert.Equal(IssueStatus.Open, NewIssue().Status);
    }

    // Tests that an issue can be moved forward in status from Open to InProgress and then to Resolved.
    [Theory]
    [InlineData(IssueStatus.InProgress)]
    [InlineData(IssueStatus.Resolved)]
    public void MoveIssueFoward(IssueStatus to)
    {
        var issue = NewIssue();

        issue.ChangeStatus(to, T0.AddHours(1));

        Assert.Equal(to, issue.Status);
        Assert.Equal(T0.AddHours(1), issue.UpdatedAt);
    }

    // Tests that an issue cannot be moved backward in status from Resolved to InProgress or from InProgress to Open.
    [Fact]
    public void OpenToclosed()
    {
        var issue = NewIssue();

        Assert.Throws<DomainRuleException>(() => issue.ChangeStatus(IssueStatus.Closed, T0));
        Assert.Equal(IssueStatus.Open, issue.Status);
    }

    // Tests that an issue cannot be reopened after being closed.
    [Fact]
    public void ClosedToReopen()
    {
        var issue = NewIssue();
        issue.ChangeStatus(IssueStatus.Resolved, T0);
        issue.ChangeStatus(IssueStatus.Closed, T0);

        Assert.Throws<DomainRuleException>(() => issue.ChangeStatus(IssueStatus.Open, T0));
    }

    // Tests that an issue cannot be created with an empty or whitespace title.
    [Fact]
    public void NoTitle()
    {
        Assert.Throws<ArgumentException>(() => new Issue("  ", null, "tester", T0));
    }
}