using System.Text.Json.Serialization;

namespace AzureMcp.Models.Discovery;

internal record ResourceGroupListResponse(
    [property: JsonPropertyName("value")] List<ResourceGroupResource> Value);

internal record ResourceGroupResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] string Location,
    [property: JsonPropertyName("properties")] ResourceGroupProperties? Properties);

internal record ResourceGroupProperties(
    [property: JsonPropertyName("provisioningState")] string? ProvisioningState);

internal record ApimInstanceListResponse(
    [property: JsonPropertyName("value")] List<ApimInstanceResource> Value);

internal record ApimInstanceResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] string Location,
    [property: JsonPropertyName("sku")] ApimSku? Sku,
    [property: JsonPropertyName("properties")] ApimInstanceProperties Properties);

internal record ApimSku(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("capacity")] int? Capacity);

internal record ApimInstanceProperties(
    [property: JsonPropertyName("publisherName")] string? PublisherName,
    [property: JsonPropertyName("publisherEmail")] string? PublisherEmail,
    [property: JsonPropertyName("gatewayUrl")] string? GatewayUrl,
    [property: JsonPropertyName("provisioningState")] string? ProvisioningState,
    [property: JsonPropertyName("resourceGroupName")] string? ResourceGroupName);

internal record WorkspaceListResponse(
    [property: JsonPropertyName("value")] List<WorkspaceResource> Value);

internal record WorkspaceResource(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("location")] string Location,
    [property: JsonPropertyName("properties")] WorkspaceProperties? Properties);

internal record WorkspaceProperties(
    [property: JsonPropertyName("customerId")] string? CustomerId,
    [property: JsonPropertyName("provisioningState")] string? ProvisioningState,
    [property: JsonPropertyName("retentionInDays")] int? RetentionInDays);
