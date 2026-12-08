using System.Net;
using System.Net.Http.Json;
using SiteIssueTracker.Contracts;

namespace SiteIssueTracker.Tests;

public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // This test class is a demonstration of how to use the ApiFactory to create an HttpClient that can be used to make requests to the API. The factory is injected into the constructor and can be used to create clients with different roles.


    [Fact]
    public async Task Anonymous_request_gets_401()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/issues");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // This test demonstrates how to use the ApiFactory to create an HttpClient with a specific role. The ClientWithRoles method is used to create a client with the "Viewer" role, which is then used to make a request to the API. The test asserts that the response status code is 403 Forbidden, indicating that the user does not have permission to create an issue.
    [Fact]
    public async Task Viewer_cannot_create_an_issue()
    {
        var response = await factory.ClientWithRoles("Viewer")
            .PostAsJsonAsync("/api/v1/issues", new CreateIssueRequest { Title = "Refused" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // This test demonstrates how to use the ApiFactory to create an HttpClient with the "Contributor" role. The client is used to make a request to create a new issue, and the test asserts that the response status code is 201 Created. The test also verifies that the created issue has an "Open" status and that the "CreatedBy" field is set to "test-user", which is the default user name used by the TestAuthHandler.
    [Fact]
    public async Task Contributor_creates_an_issue_that_starts_open()
    {
        var response = await factory.ClientWithRoles("Contributor")
            .PostAsJsonAsync("/api/v1/issues", new CreateIssueRequest { Title = "Door 214 does not latch" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<IssueDto>();
        Assert.Equal(IssueStatus.Open, created!.Status);
        Assert.Equal("test-user", created.CreatedBy);
    }

    // This test demonstrates how to use the ApiFactory to create an HttpClient with the "Contributor" role. The client is used to make a request to create a new issue, and the test asserts that the response status code is 201 Created. The test also verifies that the created issue has an "Open" status and that the "CreatedBy" field is set to "test-user", which is the default user name used by the TestAuthHandler.
    [Fact]
    public async Task Illegal_move_gets_422()
    {
        var client = factory.ClientWithRoles("Contributor");
        var created = await (await client.PostAsJsonAsync("/api/v1/issues", new CreateIssueRequest { Title = "Ceiling tile stained" }))
            .Content.ReadFromJsonAsync<IssueDto>();

        var response = await client.PatchAsJsonAsync(
            $"/api/v1/issues/{created!.Id}/status",
            new ChangeStatusRequest { Status = IssueStatus.Closed });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    // This test demonstrates how to use the ApiFactory to create an HttpClient with the "Contributor" role. The client is used to make a request to create a new issue, and then a request is made to retrieve a status summary report. The test asserts that the report contains a row for the "Open" status and that the issue count for that status is greater than or equal to 1.
    [Fact]
    public async Task Status_summary_comes_from_the_stored_procedure()
    {
        var client = factory.ClientWithRoles("Contributor");
        await client.PostAsJsonAsync("/api/v1/issues", new CreateIssueRequest { Title = "Missing outlet cover" });

        var rows = await client.GetFromJsonAsync<List<StatusSummaryRow>>("/api/v1/reports/status-summary");

        var open = Assert.Single(rows!, row => row.Status == "Open");
        Assert.True(open.IssueCount >= 1);
    }
}