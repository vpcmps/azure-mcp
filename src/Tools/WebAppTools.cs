using System.ComponentModel;
using System.Text.Json;
using AzureMcp.Models.Apim;
using AzureMcp.Services;
using ModelContextProtocol.Server;

namespace AzureMcp.Tools;

internal sealed class WebAppTools(IWebAppService webApp)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [McpServerTool]
    [Description("Lists all Azure App Service Web Apps in the configured resource group, including their state, URLs and runtime stack.")]
    public async Task<string> ListWebApps(CancellationToken ct = default)
    {
        try
        {
            var result = await webApp.ListWebAppsAsync(ct);
            return JsonSerializer.Serialize(result.Value.Select(a => new
            {
                a.Name,
                a.Location,
                a.Kind,
                State = a.Properties.State,
                DefaultHostName = a.Properties.DefaultHostName,
                Enabled = a.Properties.Enabled,
                HttpsOnly = a.Properties.HttpsOnly,
                Runtime = a.Properties.SiteConfig?.LinuxFxVersion
                       ?? a.Properties.SiteConfig?.NetFrameworkVersion
                       ?? a.Properties.SiteConfig?.NodeVersion
                       ?? a.Properties.SiteConfig?.JavaVersion
                       ?? "unknown"
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns details of a specific Azure Web App: runtime stack, state, host names, HTTPS-only setting and client certificate config.")]
    public async Task<string> GetWebAppDetails(
        [Description("Web App name (use ListWebApps to discover names)")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var app = await webApp.GetWebAppAsync(appName, ct);
            return JsonSerializer.Serialize(app, JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the App Settings (environment variables) configured for a Web App. These are key-value pairs injected at runtime.")]
    public async Task<string> GetWebAppSettings(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var settings = await webApp.GetAppSettingsAsync(appName, ct);
            return JsonSerializer.Serialize(settings.Properties ?? new Dictionary<string, string>(), JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the Connection Strings configured for a Web App, including their type (SQLAzure, Custom, etc.). Values are returned as configured in the portal.")]
    public async Task<string> GetWebAppConnectionStrings(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var result = await webApp.GetConnectionStringsAsync(appName, ct);
            return JsonSerializer.Serialize(result.Properties ?? new(), JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the general site configuration of a Web App: runtime version, Always On, HTTP/2, minimum TLS version, CORS settings, health check path, WebSockets, and logging flags.")]
    public async Task<string> GetWebAppConfig(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var config = await webApp.GetSiteConfigAsync(appName, ct);
            return JsonSerializer.Serialize(config.Properties, JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Lists all deployment slots (e.g. staging, canary) configured for a Web App, including their state and host names.")]
    public async Task<string> ListDeploymentSlots(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var result = await webApp.ListSlotsAsync(appName, ct);
            return JsonSerializer.Serialize(result.Value.Select(s => new
            {
                s.Name,
                State = s.Properties.State,
                HostNames = s.Properties.HostNames,
                HttpsOnly = s.Properties.HttpsOnly
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the health check configuration of a Web App, showing the configured health check path and whether it is enabled.")]
    public async Task<string> GetWebAppHealthCheck(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var config = await webApp.GetSiteConfigAsync(appName, ct);
            var healthCheckPath = config.Properties?.HealthCheckPath;
            return JsonSerializer.Serialize(new
            {
                AppName = appName,
                HealthCheckPath = healthCheckPath,
                Enabled = !string.IsNullOrEmpty(healthCheckPath)
            }, JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the logging configuration of a Web App: HTTP logging, detailed error logging, and remote debugging status.")]
    public async Task<string> GetWebAppLoggingConfig(
        [Description("Web App name")] string appName,
        CancellationToken ct = default)
    {
        try
        {
            var config = await webApp.GetSiteConfigAsync(appName, ct);
            return JsonSerializer.Serialize(new
            {
                AppName = appName,
                HttpLoggingEnabled = config.Properties?.HttpLoggingEnabled,
                DetailedErrorLoggingEnabled = config.Properties?.DetailedErrorLoggingEnabled,
                RemoteDebuggingEnabled = config.Properties?.RemoteDebuggingEnabled,
                FtpsState = config.Properties?.FtpsState
            }, JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }
}
