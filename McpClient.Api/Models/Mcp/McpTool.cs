namespace McpClient.Api.Models.Mcp;

public class McpTool
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public McpToolInputSchema? InputSchema { get; set; }
}

public class McpToolInputSchema
{
    public string Type { get; set; } = "object";
    public Dictionary<string, McpToolProperty>? Properties { get; set; }
    public List<string>? Required { get; set; }
}

public class McpToolProperty
{
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ListToolsResult
{
    public List<McpTool> Tools { get; set; } = new();
    public string? NextCursor { get; set; }
}

public class CallToolRequest
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object>? Arguments { get; set; }
}

public class CallToolResult
{
    public List<McpToolContent> Content { get; set; } = new();
    public bool IsError { get; set; }
}

public class McpToolContent
{
    public string Type { get; set; } = "text";
    public string Text { get; set; } = string.Empty;
}
