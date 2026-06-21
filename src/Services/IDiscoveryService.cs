using AzureMcp.Models.Discovery;

namespace AzureMcp.Services;

internal interface IDiscoveryService
{
    Task<ResourceGroupListResponse> ListResourceGroupsAsync(CancellationToken ct = default);
    Task<ApimInstanceListResponse> ListApimInstancesAsync(CancellationToken ct = default);
    Task<WorkspaceListResponse> ListLogAnalyticsWorkspacesAsync(CancellationToken ct = default);
}
