# Plane MCP Server

## Setup

1. Configure settings:
   - Edit `PlaneMcpServer/appsettings.json` for `BaseUrl`, `Workspace`, and `ProjectId`.
   - Set `PlaneApiKey` using user secrets:
     ```bash
     dotnet user-secrets set "PlaneApiKey" "your-api-key" --project PlaneMcpServer
     ```
     Or set it as an environment variable: `PlaneApiKey=...`.

2. Run the MCP server:
   ```bash
   dotnet run --project PlaneMcpServer
   ```

## Inspect With MCP Inspector

```bash
npx @modelcontextprotocol/inspector dotnet run --project PlaneMcpServer
```

From the inspector, you can invoke:
- `GetProjectStatesAsync`
- `CreateWorkItemAsync`
