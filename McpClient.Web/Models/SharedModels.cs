namespace McpClient.Web.Models;

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}

public class ChatRequest
{
    public string Model { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = new();
    public bool Stream { get; set; } = false;
}

public class ChatResponse
{
    public string Model { get; set; } = string.Empty;
    public ChatMessage? Message { get; set; }
    public bool Done { get; set; }
}

public class ModelInfo
{
    public string Name { get; set; } = string.Empty;
}

public class McpServer
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsConnected { get; set; }
}

public class McpResource
{
    public string Uri { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class McpTool
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
