using System.Net.Http;

namespace PlaneMcpServer;

public interface IPlaneApiService
{
    Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> GetProjectStatesAsync(
        CancellationToken cancellationToken = default);

    Task<HttpResponseMessage> CreateWorkItemAsync(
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
        CancellationToken cancellationToken = default);
}
