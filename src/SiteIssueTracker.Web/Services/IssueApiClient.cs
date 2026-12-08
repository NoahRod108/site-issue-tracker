using System.Net.Http.Json;
using System.Text.Json;
using SiteIssueTracker.Contracts;

namespace SiteIssueTracker.Web.Services;

public sealed class IssueApiClient(HttpClient http)
{
    public async Task<List<IssueDto>> GetIssuesAsync() =>
        await http.GetFromJsonAsync<List<IssueDto>>("api/v1/issues") ?? [];

    public async Task<List<StatusSummaryRow>> GetSummaryAsync() =>
        await http.GetFromJsonAsync<List<StatusSummaryRow>>("api/v1/reports/status-summary") ?? [];

    public async Task<string?> CreateIssueAsync(CreateIssueRequest request)
    {
        using var response = await http.PostAsJsonAsync("api/v1/issues", request);
        return await ErrorOrNullAsync(response);
    }

    public async Task<string?> ChangeStatusAsync(int id, IssueStatus status)
    {
        using var response = await http.PatchAsJsonAsync($"api/v1/issues/{id}/status", new ChangeStatusRequest { Status = status });
        return await ErrorOrNullAsync(response);
    }

    private static async Task<string?> ErrorOrNullAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return null;
        }

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
            if (problem is not null)
            {
                if (problem.Errors.Count > 0)
                {
                    return string.Join(" ", problem.Errors.SelectMany(error => error.Value));
                }

                if (problem.Detail is not null)
                {
                    return problem.Detail;
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
        }

        return $"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}";
    }
}