using System.Net.Http.Json;
using System.Text.Json;
using AzureMcp.Models.Apim;

namespace AzureMcp.Services;

internal sealed class ApimService : IApimService
{
    private readonly HttpClient _client;
    private readonly ResourceContext _context;
    private readonly string _subscriptionId;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private const string ApiVersion = "api-version=2024-05-01";

    public ApimService(IHttpClientFactory factory, ResourceContext context, string subscriptionId)
    {
        _client = factory.CreateClient("Arm");
        _context = context;
        _subscriptionId = subscriptionId;
    }

    private string BaseUrl()
    {
        if (!_context.IsApimConfigured)
            throw new InvalidOperationException(
                "APIM is not configured. Call SetActiveResources first (or run ListAvailableResources to discover options).");
        return $"https://management.azure.com/subscriptions/{_subscriptionId}/resourceGroups/{_context.ResourceGroup}/providers/Microsoft.ApiManagement/service/{_context.ApimServiceName}";
    }

    public async Task<ApiListResponse> ListApisAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/apis?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ApiListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<ApiResource> GetApiAsync(string apiId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/apis/{apiId}?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ApiResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<OperationListResponse> ListOperationsAsync(string apiId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/apis/{apiId}/operations?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<OperationListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<BackendListResponse> ListBackendsAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/backends?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<BackendListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<BackendResource> GetBackendAsync(string backendId, CancellationToken ct = default)
    {
        var id = backendId.TrimStart('/');
        var url = id.Contains("/backends/")
            ? $"https://management.azure.com/{id}?{ApiVersion}"
            : $"{BaseUrl()}/backends/{id}?{ApiVersion}";

        var response = await _client.GetAsync(url, ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<BackendResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<PolicyResource> GetGlobalPolicyAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/policies/policy?format=rawxml&{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PolicyResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<PolicyResource> GetApiPolicyAsync(string apiId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/apis/{apiId}/policies/policy?format=rawxml&{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PolicyResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<PolicyResource> GetOperationPolicyAsync(string apiId, string operationId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync(
            $"{BaseUrl()}/apis/{apiId}/operations/{operationId}/policies/policy?format=rawxml&{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PolicyResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<PolicyFragmentListResponse> ListPolicyFragmentsAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/policyFragments?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PolicyFragmentListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    public async Task<PolicyFragmentResource> GetPolicyFragmentAsync(string fragmentId, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/policyFragments/{fragmentId}?format=rawxml&{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<PolicyFragmentResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response from APIM.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        throw new AzureApiException(response.StatusCode, $"{response.ReasonPhrase}: {body}");
    }
}
