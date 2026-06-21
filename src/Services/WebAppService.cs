using System.Net.Http.Json;
using System.Text.Json;
using AzureMcp.Models.Apim;
using AzureMcp.Models.WebApp;

namespace AzureMcp.Services;

internal sealed class WebAppService : IWebAppService
{
    private readonly HttpClient _client;
    private readonly ResourceContext _context;
    private readonly string _subscriptionId;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private const string ApiVersion = "api-version=2024-04-01";

    public WebAppService(IHttpClientFactory factory, ResourceContext context, string subscriptionId)
    {
        _client = factory.CreateClient("Arm");
        _context = context;
        _subscriptionId = subscriptionId;
    }

    private string BaseUrl()
    {
        if (!_context.IsWebAppConfigured)
            throw new InvalidOperationException(
                "Resource group is not configured. Call SetActiveResources first.");
        return $"https://management.azure.com/subscriptions/{_subscriptionId}/resourceGroups/{_context.ResourceGroup}/providers/Microsoft.Web/sites";
    }

    public async Task<WebAppListResponse> ListWebAppsAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<WebAppListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<WebAppResource> GetWebAppAsync(string appName, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/{appName}?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<WebAppResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<AppSettingsResult> GetAppSettingsAsync(string appName, CancellationToken ct = default)
    {
        var response = await _client.PostAsync(
            $"{BaseUrl()}/{appName}/config/appsettings/list?{ApiVersion}", content: null, ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<AppSettingsResult>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<ConnectionStringsResult> GetConnectionStringsAsync(string appName, CancellationToken ct = default)
    {
        var response = await _client.PostAsync(
            $"{BaseUrl()}/{appName}/config/connectionstrings/list?{ApiVersion}", content: null, ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<ConnectionStringsResult>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<SiteConfigResource> GetSiteConfigAsync(string appName, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/{appName}/config/web?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<SiteConfigResource>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    public async Task<SlotListResponse> ListSlotsAsync(string appName, CancellationToken ct = default)
    {
        var response = await _client.GetAsync($"{BaseUrl()}/{appName}/slots?{ApiVersion}", ct);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<SlotListResponse>(JsonOptions, ct)
               ?? throw new InvalidOperationException("Empty response.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        throw new AzureApiException(response.StatusCode, $"{response.ReasonPhrase}: {body}");
    }
}
