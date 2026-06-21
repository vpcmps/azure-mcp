using AzureMcp.Models.Apim;

namespace AzureMcp.Services;

internal interface IApimService
{
    Task<ApiListResponse> ListApisAsync(CancellationToken ct = default);
    Task<ApiResource> GetApiAsync(string apiId, CancellationToken ct = default);
    Task<OperationListResponse> ListOperationsAsync(string apiId, CancellationToken ct = default);
    Task<BackendListResponse> ListBackendsAsync(CancellationToken ct = default);
    Task<BackendResource> GetBackendAsync(string backendId, CancellationToken ct = default);
    Task<PolicyResource> GetGlobalPolicyAsync(CancellationToken ct = default);
    Task<PolicyResource> GetApiPolicyAsync(string apiId, CancellationToken ct = default);
    Task<PolicyResource> GetOperationPolicyAsync(string apiId, string operationId, CancellationToken ct = default);
    Task<PolicyFragmentListResponse> ListPolicyFragmentsAsync(CancellationToken ct = default);
    Task<PolicyFragmentResource> GetPolicyFragmentAsync(string fragmentId, CancellationToken ct = default);
}
