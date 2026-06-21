using AzureMcp.Models.AppInsights;

namespace AzureMcp.Services;

internal interface IAppInsightsService
{
    Task<LogsQueryResult> QueryAsync(string kql, TimeSpan timeRange, CancellationToken ct = default);
    Task<LogsQueryResult> GetRecentExceptionsAsync(int hours, int top, CancellationToken ct = default);
    Task<LogsQueryResult> GetFailedRequestsAsync(int hours, string? pathFilter, int top, CancellationToken ct = default);
    Task<LogsQueryResult> GetSlowRequestsAsync(int hours, int thresholdMs, int top, CancellationToken ct = default);
    Task<LogsQueryResult> GetDependencyErrorsAsync(int hours, int top, CancellationToken ct = default);
    Task<LogsQueryResult> GetRequestsByOperationAsync(int hours, CancellationToken ct = default);
    Task<LogsQueryResult> GetExceptionsByTypeAsync(int hours, CancellationToken ct = default);
    Task<LogsQueryResult> GetAvailabilityResultsAsync(int hours, CancellationToken ct = default);
}
