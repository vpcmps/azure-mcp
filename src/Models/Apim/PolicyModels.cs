using System.Text.Json.Serialization;

namespace AzureMcp.Models.Apim;

internal record PolicyResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("properties")] PolicyProperties Properties);

internal record PolicyProperties(
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("format")] string? Format);

internal record PolicyFragmentListResponse(
    [property: JsonPropertyName("value")] List<PolicyFragmentResource> Value,
    [property: JsonPropertyName("count")] int Count);

internal record PolicyFragmentResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("properties")] PolicyFragmentProperties Properties);

internal record PolicyFragmentProperties(
    [property: JsonPropertyName("value")] string? Value,
    [property: JsonPropertyName("format")] string? Format,
    [property: JsonPropertyName("description")] string? Description);
