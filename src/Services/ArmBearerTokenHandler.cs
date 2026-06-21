using Azure.Core;

namespace AzureMcp.Services;

// DelegatingHandler that injects a fresh Bearer token for every ARM request.
// DefaultAzureCredential caches and auto-refreshes tokens internally.
internal sealed class ArmBearerTokenHandler(TokenCredential credential) : DelegatingHandler
{
    private static readonly TokenRequestContext ArmScope =
        new(["https://management.azure.com/.default"]);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await credential.GetTokenAsync(ArmScope, cancellationToken);
        request.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Token);
        return await base.SendAsync(request, cancellationToken);
    }
}
