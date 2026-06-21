using System.Net.Http.Json;
using System.Text.Json;
using AzureMcp.Models.Apim;
using AzureMcp.Models.Discovery;

namespace AzureMcp.Services;

internal sealed class DiscoveryService : IDiscoveryService
{
    private readonly HttpClient _client;
    private readonly string _subscriptionId;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private string Sub => $"https://management.azure.com/subscriptions/{_subscriptionId}";

    public DiscoveryService(IHttpClientFactory factory, string subscriptionId)
    {
        _client = factory.CreateClient("Arm");
        _subscriptionId = subscriptionId;
    }

    public async Task<ResourceGroupListResponse> ListResourceGroupsAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{Sub}/resourceGroups?api-version=2021-04-01", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ResourceGroupListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<ApimInstanceListResponse> ListApimInstancesAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync(
            $"{Sub}/providers/Microsoft.ApiManagement/service?api-version=2024-05-01", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ApimInstanceListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<WorkspaceListResponse> ListLogAnalyticsWorkspacesAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync(
            $"{Sub}/providers/Microsoft.OperationalInsights/workspaces?api-version=2022-10-01", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<WorkspaceListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        throw new AzureApiException(response.StatusCode, $"{response.ReasonPhrase}: {body}");
    }
}
