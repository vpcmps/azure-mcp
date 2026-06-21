using Azure.Core;
using Azure.Identity;
using AzureMcp.Services;
using AzureMcp.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// All logs go to stderr — stdout is reserved for the MCP JSON-RPC protocol.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// DefaultAzureCredential: resolves via Azure CLI (az login), Managed Identity, env vars, etc.
TokenCredential credential = new DefaultAzureCredential();

// ── Required config ────────────────────────────────────────────────────────

var subscriptionId = builder.Configuration["Azure:SubscriptionId"]
                  ?? builder.Configuration["AZURE_SUBSCRIPTION_ID"]
                  ?? throw new InvalidOperationException(
                         "Missing required config: AZURE_SUBSCRIPTION_ID");

// ── Resource context (loads from %APPDATA%\azure-mcp\settings.json) ────────

// Optional overrides via env vars take precedence over saved settings.json
var context = new ResourceContext
{
    ResourceGroup = builder.Configuration["AZURE_RESOURCE_GROUP"],
    ApimServiceName = builder.Configuration["APIM_SERVICE_NAME"],
    AppInsightsWorkspaceId = builder.Configuration["APPINSIGHTS_WORKSPACE_ID"]
};
context.Load(); // fills any null values from saved settings.json

builder.Services.AddSingleton(context);
builder.Services.AddSingleton(credential);
builder.Services.AddSingleton(subscriptionId); // primitive registration for injection

// ── HTTP client for ARM REST API ───────────────────────────────────────────

builder.Services.AddTransient<ArmBearerTokenHandler>();
builder.Services.AddHttpClient("Arm")
    .AddHttpMessageHandler<ArmBearerTokenHandler>();

// ── Services ───────────────────────────────────────────────────────────────

builder.Services.AddSingleton<IDiscoveryService>(sp =>
    new DiscoveryService(sp.GetRequiredService<IHttpClientFactory>(), subscriptionId));

builder.Services.AddSingleton<IApimService>(sp =>
    new ApimService(sp.GetRequiredService<IHttpClientFactory>(), context, subscriptionId));

builder.Services.AddSingleton<IAppInsightsService>(sp =>
    new AppInsightsService(credential, context));

builder.Services.AddSingleton<IWebAppService>(sp =>
    new WebAppService(sp.GetRequiredService<IHttpClientFactory>(), context, subscriptionId));

// ── MCP Server ─────────────────────────────────────────────────────────────

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<DiscoveryTools>()
    .WithTools<ApimTools>()
    .WithTools<AppInsightsTools>()
    .WithTools<WebAppTools>();

await builder.Build().RunAsync();
