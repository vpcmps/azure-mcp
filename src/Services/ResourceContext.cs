using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzureMcp.Services;

internal sealed class ResourceContext
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "azure-mcp", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions =
        new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public string? ResourceGroup { get; set; }
    public string? ApimServiceName { get; set; }
    public string? AppInsightsWorkspaceId { get; set; }

    [JsonIgnore]
    public bool IsApimConfigured =>
        !string.IsNullOrEmpty(ResourceGroup) && !string.IsNullOrEmpty(ApimServiceName);

    [JsonIgnore]
    public bool IsAppInsightsConfigured =>
        !string.IsNullOrEmpty(AppInsightsWorkspaceId);

    [JsonIgnore]
    public bool IsWebAppConfigured =>
        !string.IsNullOrEmpty(ResourceGroup);

    public void Load()
    {
        if (!File.Exists(SettingsPath)) return;
        try
        {
            var json = File.ReadAllText(SettingsPath);
            var saved = JsonSerializer.Deserialize<ResourceContext>(json, JsonOptions);
            if (saved is null) return;
            ResourceGroup ??= saved.ResourceGroup;
            ApimServiceName ??= saved.ApimServiceName;
            AppInsightsWorkspaceId ??= saved.AppInsightsWorkspaceId;
        }
        catch { /* if the file is corrupt, ignore */ }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(SettingsPath, json);
    }

    public string SettingsFilePath => SettingsPath;
}
