using Azure.Core;
using Azure.Monitor.Query;
using Azure.Monitor.Query.Models;
using AzureMcp.Models.Apim;
using OurResult = AzureMcp.Models.AppInsights.LogsQueryResult;
using OurTable = AzureMcp.Models.AppInsights.QueryTable;
using OurColumn = AzureMcp.Models.AppInsights.QueryColumn;

namespace AzureMcp.Services;

internal sealed class AppInsightsService : IAppInsightsService
{
    private readonly LogsQueryClient _client;
    private readonly ResourceContext _context;

    public AppInsightsService(TokenCredential credential, ResourceContext context)
    {
        _client = new LogsQueryClient(credential);
        _context = context;
    }

    private string WorkspaceId()
    {
        if (!_context.IsAppInsightsConfigured)
            throw new InvalidOperationException(
                "App Insights workspace is not configured. Call SetActiveResources first.");
        return _context.AppInsightsWorkspaceId!;
    }

    public async Task<OurResult> QueryAsync(string kql, TimeSpan timeRange, CancellationToken ct = default)
    {
        try
        {
            var response = await _client.QueryWorkspaceAsync(
                WorkspaceId(), kql, new QueryTimeRange(timeRange), cancellationToken: ct);

            return Map(kql, response.Value);
        }
        catch (InvalidOperationException) { throw; }
        catch (Exception ex)
        {
            return new OurResult(kql, [], ex.Message);
        }
    }

    public Task<OurResult> GetRecentExceptionsAsync(int hours, int top, CancellationToken ct = default)
        => QueryAsync($"""
            exceptions
            | where timestamp > ago({hours}h)
            | project timestamp, type, outerMessage, innermostMessage, severityLevel, cloud_RoleName, operation_Name, itemId
            | order by timestamp desc
            | take {top}
            """, TimeSpan.FromHours(hours), ct);

    public Task<OurResult> GetFailedRequestsAsync(int hours, string? pathFilter, int top, CancellationToken ct = default)
    {
        var pathClause = string.IsNullOrWhiteSpace(pathFilter)
            ? ""
            : $"| where url contains \"{pathFilter}\"";

        return QueryAsync($"""
            requests
            | where timestamp > ago({hours}h)
            | where success == false or resultCode >= 400
            {pathClause}
            | project timestamp, name, url, resultCode, duration, cloud_RoleName, operation_Id, itemId
            | order by timestamp desc
            | take {top}
            """, TimeSpan.FromHours(hours), ct);
    }

    public Task<OurResult> GetSlowRequestsAsync(int hours, int thresholdMs, int top, CancellationToken ct = default)
        => QueryAsync($"""
            requests
            | where timestamp > ago({hours}h)
            | where duration > {thresholdMs}
            | project timestamp, name, url, duration, resultCode, cloud_RoleName, operation_Id
            | order by duration desc
            | take {top}
            """, TimeSpan.FromHours(hours), ct);

    public Task<OurResult> GetDependencyErrorsAsync(int hours, int top, CancellationToken ct = default)
        => QueryAsync($"""
            dependencies
            | where timestamp > ago({hours}h)
            | where success == false
            | project timestamp, name, target, type, resultCode, duration, data, cloud_RoleName, operation_Id
            | order by timestamp desc
            | take {top}
            """, TimeSpan.FromHours(hours), ct);

    public Task<OurResult> GetRequestsByOperationAsync(int hours, CancellationToken ct = default)
        => QueryAsync($"""
            requests
            | where timestamp > ago({hours}h)
            | summarize
                TotalRequests = count(),
                FailedRequests = countif(success == false),
                AvgDurationMs = avg(duration),
                P95DurationMs = percentile(duration, 95)
              by name, cloud_RoleName
            | order by TotalRequests desc
            """, TimeSpan.FromHours(hours), ct);

    public Task<OurResult> GetExceptionsByTypeAsync(int hours, CancellationToken ct = default)
        => QueryAsync($"""
            exceptions
            | where timestamp > ago({hours}h)
            | summarize Count = count(), LastSeen = max(timestamp) by type, outerMessage, cloud_RoleName
            | order by Count desc
            """, TimeSpan.FromHours(hours), ct);

    public Task<OurResult> GetAvailabilityResultsAsync(int hours, CancellationToken ct = default)
        => QueryAsync($"""
            availabilityResults
            | where timestamp > ago({hours}h)
            | summarize
                TotalRuns = count(),
                Passed = countif(success == 1),
                Failed = countif(success == 0),
                AvgDurationMs = avg(duration)
              by name, location
            | extend SuccessRate = round(todouble(Passed) / TotalRuns * 100, 2)
            | order by SuccessRate asc
            """, TimeSpan.FromHours(hours), ct);

    private static OurResult Map(string kql, LogsQueryResult sdkResult)
    {
        var tables = sdkResult.AllTables.Select(t => new OurTable(
            t.Name,
            t.Columns.Select(c => new OurColumn(c.Name, c.Type.ToString())).ToList(),
            t.Rows.Select(r => r.Select(cell => (object?)cell?.ToString()).ToList()).ToList()
        )).ToList();

        return new OurResult(kql, tables);
    }
}
