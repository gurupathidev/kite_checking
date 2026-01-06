namespace McpClient.Api.Models.Mcp;

public class McpPrompt
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<McpPromptArgument>? Arguments { get; set; }
}

public class McpPromptArgument
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Required { get; set; }
}

public class ListPromptsResult
{
    public List<McpPrompt> Prompts { get; set; } = new();
    public string? NextCursor { get; set; }
}

public class GetPromptRequest
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, string>? Arguments { get; set; }
}

public class GetPromptResult
{
    public string? Description { get; set; }
    public List<McpPromptMessage> Messages { get; set; } = new();
}

public class McpPromptMessage
{
    public string Role { get; set; } = string.Empty;
    public McpPromptContent Content { get; set; } = new();
}

public class McpPromptContent
{
    public string Type { get; set; } = "text";
    public string Text { get; set; } = string.Empty;
}
