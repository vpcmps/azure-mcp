using System.ComponentModel;
using System.Text.Json;
using AzureMcp.Models.Apim;
using AzureMcp.Services;
using ModelContextProtocol.Server;

namespace AzureMcp.Tools;

internal sealed class DiscoveryTools(IDiscoveryService discovery, ResourceContext context)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [McpServerTool]
    [Description("""
        Lists all available Azure resources in the subscription that this MCP server can work with:
        APIM instances (with gateway URL and SKU), Log Analytics workspaces (with workspace ID for App Insights queries),
        and resource groups. Use the results to call SetActiveResources and configure which ones to use.
        """)]
    public async Task<string> ListAvailableResources(CancellationToken ct = default)
    {
        try
        {
            var apimTask = discovery.ListApimInstancesAsync(ct);
            var workspacesTask = discovery.ListLogAnalyticsWorkspacesAsync(ct);
            var rgTask = discovery.ListResourceGroupsAsync(ct);

            await Task.WhenAll(apimTask, workspacesTask, rgTask);

            var apims = (await apimTask).Value.Select(a => new
            {
                a.Name,
                ResourceGroup = ExtractResourceGroup(a.Id),
                GatewayUrl = a.Properties.GatewayUrl,
                Sku = a.Sku?.Name,
                State = a.Properties.ProvisioningState
            });

            var workspaces = (await workspacesTask).Value.Select(w => new
            {
                w.Name,
                WorkspaceId = w.Properties?.CustomerId,
                ResourceGroup = ExtractResourceGroup(w.Id),
                w.Location,
                RetentionDays = w.Properties?.RetentionInDays
            });

            var resourceGroups = (await rgTask).Value.Select(rg => new
            {
                rg.Name,
                rg.Location,
                State = rg.Properties?.ProvisioningState
            });

            return JsonSerializer.Serialize(new
            {
                ApimInstances = apims,
                LogAnalyticsWorkspaces = workspaces,
                ResourceGroups = resourceGroups,
                Instructions = "Call SetActiveResources with the chosen resourceGroup, apimServiceName, and appInsightsWorkspaceId to configure this MCP server."
            }, JsonOptions);
        }
        catch (AzureApiException ex) { return $"Azure error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("""
        Configures which Azure resources this MCP server should target and saves the selection to
        %APPDATA%\azure-mcp\settings.json so it persists across sessions.
        After calling this, all APIM, App Insights and Web App tools will use the specified resources automatically.
        Use ListAvailableResources first to discover what is available in the subscription.
        """)]
    public Task<string> SetActiveResources(
        [Description("Resource group name that contains the APIM service and Web Apps")] string resourceGroup,
        [Description("APIM service name (from ListAvailableResources)")] string apimServiceName,
        [Description("Log Analytics workspace ID (the 'workspaceId' GUID from ListAvailableResources, not the resource name)")] string appInsightsWorkspaceId,
        CancellationToken ct = default)
    {
        context.ResourceGroup = resourceGroup;
        context.ApimServiceName = apimServiceName;
        context.AppInsightsWorkspaceId = appInsightsWorkspaceId;
        context.Save();

        return Task.FromResult(JsonSerializer.Serialize(new
        {
            Message = "Configuration saved successfully.",
            SavedTo = context.SettingsFilePath,
            ActiveConfiguration = new
            {
                ResourceGroup = resourceGroup,
                ApimServiceName = apimServiceName,
                AppInsightsWorkspaceId = appInsightsWorkspaceId
            },
            Note = "All APIM, App Insights and Web App tools will now use these resources. The configuration persists across sessions."
        }, JsonOptions));
    }

    [McpServerTool]
    [Description("Shows the currently active resource configuration for this MCP server, including which APIM instance, App Insights workspace and resource group are being used.")]
    public Task<string> ShowCurrentConfiguration(CancellationToken ct = default)
    {
        return Task.FromResult(JsonSerializer.Serialize(new
        {
            IsApimConfigured = context.IsApimConfigured,
            IsAppInsightsConfigured = context.IsAppInsightsConfigured,
            IsWebAppConfigured = context.IsWebAppConfigured,
            Configuration = new
            {
                ResourceGroup = context.ResourceGroup ?? "(not set)",
                ApimServiceName = context.ApimServiceName ?? "(not set)",
                AppInsightsWorkspaceId = context.AppInsightsWorkspaceId ?? "(not set)"
            },
            SettingsFile = context.SettingsFilePath,
            Hint = context.IsApimConfigured && context.IsAppInsightsConfigured
                ? "Configuration is complete. All tools are ready to use."
                : "Run ListAvailableResources then SetActiveResources to configure."
        }, JsonOptions));
    }

    private static string ExtractResourceGroup(string resourceId)
    {
        // /subscriptions/{sub}/resourceGroups/{rg}/providers/...
        var parts = resourceId.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var rgIndex = Array.FindIndex(parts, p => p.Equals("resourceGroups", StringComparison.OrdinalIgnoreCase));
        return rgIndex >= 0 && rgIndex + 1 < parts.Length ? parts[rgIndex + 1] : "unknown";
    }
}
