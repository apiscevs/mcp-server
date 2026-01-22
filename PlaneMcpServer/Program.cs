using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using PlaneMcpServer;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables();

var baseUrl = builder.Configuration["BaseUrl"]
    ?? throw new InvalidOperationException("BaseUrl is missing from configuration.");
var workspace = builder.Configuration["Workspace"]
    ?? throw new InvalidOperationException("Workspace is missing from configuration.");
var projectId = builder.Configuration["ProjectId"]
    ?? throw new InvalidOperationException("ProjectId is missing from configuration.");
var planeApiKey = builder.Configuration["PlaneApiKey"]
    ?? throw new InvalidOperationException("PlaneApiKey is missing from configuration.");

var appConfiguration = new AppConfiguration
{
    BaseUrl = baseUrl,
    Workspace = workspace,
    ProjectId = projectId,
    PlaneApiKey = planeApiKey
};

builder.Services.AddSingleton(appConfiguration);
builder.Services.AddHttpClient<IPlaneApiService, PlaneApiService>(client =>
{
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();
await app.RunAsync();
