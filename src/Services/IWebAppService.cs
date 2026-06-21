using AzureMcp.Models.WebApp;

namespace AzureMcp.Services;

internal interface IWebAppService
{
    Task<WebAppListResponse> ListWebAppsAsync(CancellationToken ct = default);
    Task<WebAppResource> GetWebAppAsync(string appName, CancellationToken ct = default);
    Task<AppSettingsResult> GetAppSettingsAsync(string appName, CancellationToken ct = default);
    Task<ConnectionStringsResult> GetConnectionStringsAsync(string appName, CancellationToken ct = default);
    Task<SiteConfigResource> GetSiteConfigAsync(string appName, CancellationToken ct = default);
    Task<SlotListResponse> ListSlotsAsync(string appName, CancellationToken ct = default);
}
