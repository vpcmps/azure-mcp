using System.ComponentModel;
using System.Text.Json;
using System.Text.RegularExpressions;
using AzureMcp.Models.Apim;
using AzureMcp.Services;
using ModelContextProtocol.Server;

namespace AzureMcp.Tools;

internal sealed class ApimTools(IApimService apim)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    [McpServerTool]
    [Description("Lists all APIs registered in the APIM service, including their paths, display names, service URLs and protocols.")]
    public async Task<string> ListApis(CancellationToken ct = default)
    {
        try
        {
            var result = await apim.ListApisAsync(ct);
            return JsonSerializer.Serialize(result.Value.Select(a => new
            {
                a.Name,
                a.Properties.DisplayName,
                a.Properties.Path,
                a.Properties.ServiceUrl,
                a.Properties.Protocols,
                a.Properties.Description,
                a.Properties.ApiRevision,
                a.Properties.IsCurrent
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns full details of a specific API in APIM: display name, path, service URL, protocols, revision and description.")]
    public async Task<string> GetApiDetails(
        [Description("API ID or name (use ListApis to discover valid IDs)")] string apiId,
        CancellationToken ct = default)
    {
        try
        {
            var api = await apim.GetApiAsync(apiId, ct);
            return JsonSerializer.Serialize(new
            {
                api.Name,
                api.Properties.DisplayName,
                api.Properties.Path,
                api.Properties.ServiceUrl,
                api.Properties.Protocols,
                api.Properties.Description,
                api.Properties.ApiRevision,
                api.Properties.SubscriptionRequired,
                api.Properties.ApiType
            }, JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Lists all operations (endpoints) of a specific API in APIM, including HTTP method, URL template and description.")]
    public async Task<string> ListApiOperations(
        [Description("API ID or name (use ListApis to discover valid IDs)")] string apiId,
        CancellationToken ct = default)
    {
        try
        {
            var result = await apim.ListOperationsAsync(apiId, ct);
            return JsonSerializer.Serialize(result.Value.Select(o => new
            {
                o.Name,
                o.Properties.DisplayName,
                o.Properties.Method,
                o.Properties.UrlTemplate,
                o.Properties.Description
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("""
        Given an HTTP method and URL path, finds the matching API and operation in APIM and returns a consolidated explanation:
        the API name and path, the matched operation, the effective policies (global, API-level and operation-level policy XML),
        and the backend service destination. Use this to understand the full flow of any endpoint through the gateway.
        """)]
    public async Task<string> ExplainEndpoint(
        [Description("HTTP method, e.g. GET, POST, PUT, DELETE, PATCH")] string method,
        [Description("Request path as received by the gateway, e.g. /payments/v1/charge or /api/orders/123")] string path,
        CancellationToken ct = default)
    {
        try
        {
            // Normalize
            method = method.ToUpperInvariant().Trim();
            path = path.Trim();

            // 1. Find matching API by path prefix
            var allApis = await apim.ListApisAsync(ct);
            var matchedApi = allApis.Value
                .Where(a => path.StartsWith("/" + a.Properties.Path.TrimStart('/'), StringComparison.OrdinalIgnoreCase)
                         || path.StartsWith(a.Properties.Path, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.Properties.Path.Length) // most specific match first
                .FirstOrDefault();

            if (matchedApi is null)
                return $"No API found in APIM whose path prefix matches '{path}'. Use ListApis to see registered paths.";

            var apiId = matchedApi.Name;
            var apiPath = "/" + matchedApi.Properties.Path.TrimStart('/');

            // 2. Find matching operation
            var operations = await apim.ListOperationsAsync(apiId, ct);
            var relativeToApi = path.Substring(apiPath.Length).TrimStart('/');
            var matchedOp = operations.Value
                .Where(o => o.Properties.Method.Equals(method, StringComparison.OrdinalIgnoreCase)
                         && PathMatchesTemplate(relativeToApi, o.Properties.UrlTemplate))
                .FirstOrDefault();

            // 3. Fetch policies in parallel
            var globalPolicyTask = SafeGetPolicy(() => apim.GetGlobalPolicyAsync(ct));
            var apiPolicyTask = SafeGetPolicy(() => apim.GetApiPolicyAsync(apiId, ct));
            var operationPolicyTask = matchedOp is not null
                ? SafeGetPolicy(() => apim.GetOperationPolicyAsync(apiId, matchedOp.Name, ct))
                : Task.FromResult<string?>(null);

            await Task.WhenAll(globalPolicyTask, apiPolicyTask, operationPolicyTask);

            var globalPolicy = await globalPolicyTask;
            var apiPolicy = await apiPolicyTask;
            var operationPolicy = await operationPolicyTask;

            // 4. Extract backend from policies (set-backend-service)
            string? backendId = ExtractBackendId(operationPolicy ?? apiPolicy ?? globalPolicy ?? "");
            BackendResource? backend = null;
            if (!string.IsNullOrEmpty(backendId))
            {
                try { backend = await apim.GetBackendAsync(backendId, ct); }
                catch { /* backend lookup is best-effort */ }
            }

            var result = new
            {
                MatchedApi = new
                {
                    matchedApi.Name,
                    matchedApi.Properties.DisplayName,
                    matchedApi.Properties.Path,
                    matchedApi.Properties.ServiceUrl,
                    matchedApi.Properties.Protocols
                },
                MatchedOperation = matchedOp is null ? null : new
                {
                    matchedOp.Name,
                    matchedOp.Properties.DisplayName,
                    matchedOp.Properties.Method,
                    matchedOp.Properties.UrlTemplate,
                    matchedOp.Properties.Description
                },
                Policies = new
                {
                    Global = globalPolicy,
                    ApiLevel = apiPolicy,
                    OperationLevel = operationPolicy
                },
                Backend = backend is null ? (object?)backendId : new
                {
                    backend.Name,
                    backend.Properties.Url,
                    backend.Properties.Protocol,
                    backend.Properties.Description
                }
            };

            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Lists all backend services configured in APIM, including their URLs, protocols and circuit breaker rules.")]
    public async Task<string> ListBackends(CancellationToken ct = default)
    {
        try
        {
            var result = await apim.ListBackendsAsync(ct);
            return JsonSerializer.Serialize(result.Value.Select(b => new
            {
                b.Name,
                b.Properties.Url,
                b.Properties.Protocol,
                b.Properties.Description,
                b.Properties.Title,
                HasCircuitBreaker = b.Properties.CircuitBreaker?.Rules?.Count > 0
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns full details of a backend service configured in APIM: URL, protocol, TLS settings, credentials and circuit breaker rules.")]
    public async Task<string> GetBackend(
        [Description("Backend ID or name (use ListBackends to discover valid IDs)")] string backendId,
        CancellationToken ct = default)
    {
        try
        {
            var backend = await apim.GetBackendAsync(backendId, ct);
            return JsonSerializer.Serialize(backend, JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the global (service-level) APIM policy XML that applies to all APIs and operations.")]
    public async Task<string> GetGlobalPolicy(CancellationToken ct = default)
    {
        try
        {
            var policy = await apim.GetGlobalPolicyAsync(ct);
            return policy.Properties.Value;
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the API-level policy XML for a specific API in APIM.")]
    public async Task<string> GetApiPolicy(
        [Description("API ID or name (use ListApis to discover valid IDs)")] string apiId,
        CancellationToken ct = default)
    {
        try
        {
            var policy = await apim.GetApiPolicyAsync(apiId, ct);
            return policy.Properties.Value;
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the operation-level policy XML for a specific operation within an API in APIM.")]
    public async Task<string> GetOperationPolicy(
        [Description("API ID or name")] string apiId,
        [Description("Operation ID or name (use ListApiOperations to discover valid IDs)")] string operationId,
        CancellationToken ct = default)
    {
        try
        {
            var policy = await apim.GetOperationPolicyAsync(apiId, operationId, ct);
            return policy.Properties.Value;
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Lists all reusable policy fragments configured in APIM, with their names and descriptions.")]
    public async Task<string> ListPolicyFragments(CancellationToken ct = default)
    {
        try
        {
            var result = await apim.ListPolicyFragmentsAsync(ct);
            return JsonSerializer.Serialize(result.Value.Select(f => new
            {
                f.Name,
                f.Properties.Description,
                f.Properties.Format
            }), JsonOptions);
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    [McpServerTool]
    [Description("Returns the XML content of a specific policy fragment in APIM.")]
    public async Task<string> GetPolicyFragment(
        [Description("Policy fragment ID or name (use ListPolicyFragments to discover valid IDs)")] string fragmentId,
        CancellationToken ct = default)
    {
        try
        {
            var fragment = await apim.GetPolicyFragmentAsync(fragmentId, ct);
            return fragment.Properties.Value ?? $"Fragment '{fragmentId}' has no content.";
        }
        catch (AzureApiException ex) { return $"APIM error {(int)ex.StatusCode}: {ex.Message}"; }
        catch (Exception ex) { return $"Unexpected error: {ex.Message}"; }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static async Task<string?> SafeGetPolicy(Func<Task<PolicyResource>> fetch)
    {
        try { return (await fetch()).Properties.Value; }
        catch { return null; }
    }

    // Matches a concrete path segment against an APIM URL template (e.g. "orders/{id}/items")
    private static bool PathMatchesTemplate(string path, string template)
    {
        if (string.IsNullOrEmpty(template) || template == "/") return string.IsNullOrEmpty(path);

        template = template.TrimStart('/');
        path = path.TrimStart('/').Split('?')[0]; // ignore query string

        // Convert template parameters {param} to a regex wildcard
        var pattern = "^" + Regex.Replace(Regex.Escape(template), @"\\\{[^}]+\\\}", "[^/]+") + "$";
        return Regex.IsMatch(path, pattern, RegexOptions.IgnoreCase);
    }

    // Extracts the backend-id attribute from a <set-backend-service> policy element
    private static string? ExtractBackendId(string policyXml)
    {
        if (string.IsNullOrEmpty(policyXml)) return null;
        var match = Regex.Match(policyXml, @"<set-backend-service\s[^>]*backend-id=""([^""]+)""", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }
}
