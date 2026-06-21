using System.ComponentModel;
using System.Text.Json;
using AzureMcp.Services;
using ModelContextProtocol.Server;

namespace AzureMcp.Tools;

internal sealed class AppInsightsTools(IAppInsightsService insights)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [McpServerTool]
    [Description("Executes an arbitrary KQL query against the Application Insights Log Analytics workspace. Use this for custom diagnostics, ad-hoc investigations or any query not covered by the other tools.")]
    public async Task<string> QueryLogs(
        [Description("KQL query to execute, e.g. 'requests | where timestamp > ago(1h) | take 10'")] string kql,
        [Description("Time window in hours to look back. Defaults to 24.")] int hours = 24,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.QueryAsync(kql, TimeSpan.FromHours(hours), ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns recent exceptions from Application Insights, including exception type, message, inner exception and the cloud role that threw it. Useful for diagnosing errors reported by users or monitors.")]
    public async Task<string> GetRecentExceptions(
        [Description("How many hours to look back. Defaults to 4.")] int hours = 4,
        [Description("Maximum number of exceptions to return. Defaults to 50.")] int top = 50,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetRecentExceptionsAsync(hours, top, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns failed HTTP requests (status code >= 400) from Application Insights. Optionally filters by URL path substring. Useful for identifying which endpoints are failing and for which clients.")]
    public async Task<string> GetFailedRequests(
        [Description("How many hours to look back. Defaults to 4.")] int hours = 4,
        [Description("Optional URL path substring to filter, e.g. /payments or /api/orders")] string? pathFilter = null,
        [Description("Maximum number of requests to return. Defaults to 50.")] int top = 50,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetFailedRequestsAsync(hours, pathFilter, top, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the slowest HTTP requests above a given duration threshold from Application Insights. Use to identify performance bottlenecks.")]
    public async Task<string> GetSlowRequests(
        [Description("How many hours to look back. Defaults to 4.")] int hours = 4,
        [Description("Minimum duration in milliseconds to consider a request slow. Defaults to 2000 (2s).")] int thresholdMs = 2000,
        [Description("Maximum number of requests to return. Defaults to 30.")] int top = 30,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetSlowRequestsAsync(hours, thresholdMs, top, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns failed dependency calls (to databases, external APIs, service buses, etc.) tracked by Application Insights. Use to identify which downstream service is causing failures.")]
    public async Task<string> GetDependencyErrors(
        [Description("How many hours to look back. Defaults to 4.")] int hours = 4,
        [Description("Maximum number of dependency errors to return. Defaults to 50.")] int top = 50,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetDependencyErrorsAsync(hours, top, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Aggregates request telemetry by operation name and cloud role, showing total count, failure count, average duration and P95 duration. Use to get a traffic and health summary per endpoint.")]
    public async Task<string> GetRequestsByOperation(
        [Description("How many hours to look back. Defaults to 24.")] int hours = 24,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetRequestsByOperationAsync(hours, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Groups and counts exceptions by type and message, showing how many times each error occurred and when it was last seen. Use to prioritize the most impactful exceptions.")]
    public async Task<string> GetExceptionsByType(
        [Description("How many hours to look back. Defaults to 24.")] int hours = 24,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetExceptionsByTypeAsync(hours, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns aggregated results of availability (ping) tests from Application Insights, showing success rate and average duration per test and location. Use to check if endpoints are up.")]
    public async Task<string> GetAvailabilityResults(
        [Description("How many hours to look back. Defaults to 24.")] int hours = 24,
        CancellationToken ct = default)
    {
        try
        {
            var result = await insights.GetAvailabilityResultsAsync(hours, ct);
            if (result.ErrorMessage is not null)
                return $"Query error: {result.ErrorMessage}";
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }
}
