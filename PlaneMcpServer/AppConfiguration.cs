namespace PlaneMcpServer;

public sealed class AppConfiguration
{
    public string? BaseUrl { get; init; }
    public string? Workspace { get; init; }
    public string? ProjectId { get; init; }
    public string? PlaneApiKey { get; init; }
}
