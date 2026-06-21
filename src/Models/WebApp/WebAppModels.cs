using System.Text.Json.Serialization;

namespace AzureMcp.Models.WebApp;

internal record WebAppListResponse(
    [property: JsonPropertyName("value")] List<WebAppResource> Value);

internal record WebAppResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] string Location,
    [property: JsonPropertyName("kind")] string? Kind,
    [property: JsonPropertyName("properties")] WebAppProperties Properties);

internal record WebAppProperties(
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("hostNames")] List<string>? HostNames,
    [property: JsonPropertyName("defaultHostName")] string? DefaultHostName,
    [property: JsonPropertyName("enabled")] bool? Enabled,
    [property: JsonPropertyName("httpsOnly")] bool? HttpsOnly,
    [property: JsonPropertyName("siteConfig")] SiteConfigSummary? SiteConfig,
    [property: JsonPropertyName("sku")] string? Sku,
    [property: JsonPropertyName("clientCertEnabled")] bool? ClientCertEnabled);

internal record SiteConfigSummary(
    [property: JsonPropertyName("netFrameworkVersion")] string? NetFrameworkVersion,
    [property: JsonPropertyName("javaVersion")] string? JavaVersion,
    [property: JsonPropertyName("phpVersion")] string? PhpVersion,
    [property: JsonPropertyName("nodeVersion")] string? NodeVersion,
    [property: JsonPropertyName("pythonVersion")] string? PythonVersion,
    [property: JsonPropertyName("linuxFxVersion")] string? LinuxFxVersion,
    [property: JsonPropertyName("alwaysOn")] bool? AlwaysOn,
    [property: JsonPropertyName("http20Enabled")] bool? Http20Enabled,
    [property: JsonPropertyName("minTlsVersion")] string? MinTlsVersion,
    [property: JsonPropertyName("cors")] CorsSettings? Cors,
    [property: JsonPropertyName("healthCheckPath")] string? HealthCheckPath);

internal record CorsSettings(
    [property: JsonPropertyName("allowedOrigins")] List<string>? AllowedOrigins,
    [property: JsonPropertyName("supportCredentials")] bool? SupportCredentials);

internal record AppSettingsResult(
    [property: JsonPropertyName("properties")] Dictionary<string, string>? Properties);

internal record ConnectionStringsResult(
    [property: JsonPropertyName("properties")] Dictionary<string, ConnectionStringValue>? Properties);

internal record ConnectionStringValue(
    [property: JsonPropertyName("value")] string? Value,
    [property: JsonPropertyName("type")] string? Type);

internal record SiteConfigResource(
    [property: JsonPropertyName("properties")] SiteConfigFull? Properties);

internal record SiteConfigFull(
    [property: JsonPropertyName("netFrameworkVersion")] string? NetFrameworkVersion,
    [property: JsonPropertyName("javaVersion")] string? JavaVersion,
    [property: JsonPropertyName("phpVersion")] string? PhpVersion,
    [property: JsonPropertyName("nodeVersion")] string? NodeVersion,
    [property: JsonPropertyName("pythonVersion")] string? PythonVersion,
    [property: JsonPropertyName("linuxFxVersion")] string? LinuxFxVersion,
    [property: JsonPropertyName("alwaysOn")] bool? AlwaysOn,
    [property: JsonPropertyName("http20Enabled")] bool? Http20Enabled,
    [property: JsonPropertyName("minTlsVersion")] string? MinTlsVersion,
    [property: JsonPropertyName("cors")] CorsSettings? Cors,
    [property: JsonPropertyName("healthCheckPath")] string? HealthCheckPath,
    [property: JsonPropertyName("ftpsState")] string? FtpsState,
    [property: JsonPropertyName("use32BitWorkerProcess")] bool? Use32BitWorkerProcess,
    [property: JsonPropertyName("webSocketsEnabled")] bool? WebSocketsEnabled,
    [property: JsonPropertyName("remoteDebuggingEnabled")] bool? RemoteDebuggingEnabled,
    [property: JsonPropertyName("httpLoggingEnabled")] bool? HttpLoggingEnabled,
    [property: JsonPropertyName("detailedErrorLoggingEnabled")] bool? DetailedErrorLoggingEnabled);

internal record SlotListResponse(
    [property: JsonPropertyName("value")] List<WebAppResource> Value);
