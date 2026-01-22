using System.ComponentModel;
using ModelContextProtocol.Server;

namespace PlaneMcpServer;

[McpServerToolType]
public class PlaneTools
{
    [McpServerTool, Description("List all possible Plane statuses (states) for the configured workspace/project. Use this to discover state IDs before creating work items.")]
    public static async Task<string> GetProjectStatesAsync(
        IPlaneApiService planeApiService,
        CancellationToken cancellationToken = default)
    {
        var response = await planeApiService.GetProjectStatesAsync(cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        return $"Status: {(int)response.StatusCode} {response.StatusCode}\n{responseBody}";
    }

    [McpServerTool, Description("Creates a new work item in the configured Plane workspace/project.")]
    public static async Task<string> CreateWorkItemAsync(
        IPlaneApiService planeApiService,
        [Description("Name of the work item.")] string name,
        [Description("HTML-formatted description of the work item.")] string? descriptionHtml = null,
        [Description("ID of the state for the work item. Use GetProjectStatesAsync to list available states and IDs.")] string? state = null,
        [Description("Array of user IDs to assign to the work item.")] IReadOnlyCollection<string>? assignees = null,
        [Description("Priority level: none, urgent, high, medium, low.")] string? priority = null,
        [Description("Array of label IDs to apply to the work item.")] IReadOnlyCollection<string>? labels = null,
        [Description("ID of the parent work item.")] string? parent = null,
        [Description("Estimate points for the work item (0-7).")] string? estimatePoint = null,
        [Description("ID of the work item type.")] string? type = null,
        [Description("ID of the module the work item belongs to.")] string? module = null,
        [Description("Start date in YYYY-MM-DD format.")] string? startDate = null,
        [Description("Target completion date in YYYY-MM-DD format.")] string? targetDate = null,
        CancellationToken cancellationToken = default)
    {
        var response = await planeApiService.CreateWorkItemAsync(
            name,
            descriptionHtml,
            state,
            assignees,
            priority,
            labels,
            parent,
            estimatePoint,
            type,
            module,
            startDate,
            targetDate,
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        return $"Status: {(int)response.StatusCode} {response.StatusCode}\n{responseBody}";
    }
}
