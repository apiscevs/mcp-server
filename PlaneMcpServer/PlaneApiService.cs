using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PlaneMcpServer;

public sealed class PlaneApiService : IPlaneApiService
{
    private readonly HttpClient _httpClient;
    private readonly AppConfiguration _configuration;

    public PlaneApiService(HttpClient httpClient, AppConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.SendAsync(request, cancellationToken);
    }

    public Task<HttpResponseMessage> GetProjectStatesAsync(
        CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/v1/workspaces/{_configuration.Workspace}/projects/{_configuration.ProjectId}/states/");
        request.Headers.Add("x-api-key", _configuration.PlaneApiKey);

        return _httpClient.SendAsync(request, cancellationToken);
    }

    public Task<HttpResponseMessage> CreateWorkItemAsync(
        string name,
        string? descriptionHtml = null,
        string? state = null,
        IReadOnlyCollection<string>? assignees = null,
        string? priority = null,
        IReadOnlyCollection<string>? labels = null,
        string? parent = null,
        string? estimatePoint = null,
        string? type = null,
        string? module = null,
        string? startDate = null,
        string? targetDate = null,
        CancellationToken cancellationToken = default)
    {
        var safeDescriptionHtml = string.IsNullOrWhiteSpace(descriptionHtml)
            ? "<p></p>"
            : descriptionHtml;

        var payload = new Dictionary<string, object?>
        {
            ["name"] = name,
            ["description_html"] = safeDescriptionHtml,
            ["state"] = state,
            ["assignees"] = assignees ?? [],
            ["priority"] = priority ?? "none",
            ["labels"] = labels ?? [],
            ["parent"] = parent,
            ["estimate_point"] = estimatePoint,
            ["type"] = type,
            ["module"] = module,
            ["start_date"] = startDate,
            ["target_date"] = targetDate
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"api/v1/workspaces/{_configuration.Workspace}/projects/{_configuration.ProjectId}/work-items/");
        request.Headers.Add("x-api-key", _configuration.PlaneApiKey);
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        return _httpClient.SendAsync(request, cancellationToken);
    }
}
