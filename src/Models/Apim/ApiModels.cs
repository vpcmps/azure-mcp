using System.Text.Json.Serialization;

namespace AzureMcp.Models.Apim;

internal record ApiListResponse(
    [property: JsonPropertyName("value")] List<ApiResource> Value,
    [property: JsonPropertyName("count")] int Count);

internal record ApiResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("properties")] ApiProperties Properties);

internal record ApiProperties(
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("apiRevision")] string? ApiRevision,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("serviceUrl")] string? ServiceUrl,
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("protocols")] List<string>? Protocols,
    [property: JsonPropertyName("subscriptionRequired")] bool? SubscriptionRequired,
    [property: JsonPropertyName("isCurrent")] bool? IsCurrent,
    [property: JsonPropertyName("apiType")] string? ApiType);

internal record OperationListResponse(
    [property: JsonPropertyName("value")] List<OperationResource> Value,
    [property: JsonPropertyName("count")] int Count);

internal record OperationResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("properties")] OperationProperties Properties);

internal record OperationProperties(
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("method")] string Method,
    [property: JsonPropertyName("urlTemplate")] string UrlTemplate,
    [property: JsonPropertyName("description")] string? Description);

internal record BackendListResponse(
    [property: JsonPropertyName("value")] List<BackendResource> Value,
    [property: JsonPropertyName("count")] int Count);

internal record BackendResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("properties")] BackendProperties Properties);

internal record BackendProperties(
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("protocol")] string Protocol,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("tls")] BackendTls? Tls,
    [property: JsonPropertyName("credentials")] BackendCredentials? Credentials,
    [property: JsonPropertyName("circuitBreaker")] BackendCircuitBreaker? CircuitBreaker);

internal record BackendTls(
    [property: JsonPropertyName("validateCertificateChain")] bool? ValidateCertificateChain,
    [property: JsonPropertyName("validateCertificateName")] bool? ValidateCertificateName);

internal record BackendCredentials(
    [property: JsonPropertyName("header")] Dictionary<string, List<string>>? Header,
    [property: JsonPropertyName("query")] Dictionary<string, List<string>>? Query);

internal record BackendCircuitBreaker(
    [property: JsonPropertyName("rules")] List<CircuitBreakerRule>? Rules);

internal record CircuitBreakerRule(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("failureCondition")] CircuitBreakerFailureCondition? FailureCondition,
    [property: JsonPropertyName("tripDuration")] string? TripDuration);

internal record CircuitBreakerFailureCondition(
    [property: JsonPropertyName("count")] int? Count,
    [property: JsonPropertyName("percentage")] double? Percentage,
    [property: JsonPropertyName("interval")] string? Interval,
    [property: JsonPropertyName("statusCodeRanges")] List<StatusCodeRange>? StatusCodeRanges);

internal record StatusCodeRange(
    [property: JsonPropertyName("min")] int Min,
    [property: JsonPropertyName("max")] int Max);

internal sealed class AzureApiException : Exception
{
    public System.Net.HttpStatusCode StatusCode { get; }
    public AzureApiException(System.Net.HttpStatusCode status, string message) : base(message)
        => StatusCode = status;
}
