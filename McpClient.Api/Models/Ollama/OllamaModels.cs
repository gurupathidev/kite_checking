namespace McpClient.Api.Models.Ollama;

public class ChatRequest
{
    public string Model { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = new();
    public bool Stream { get; set; } = false;
    public ChatOptions? Options { get; set; }
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class ChatOptions
{
    public double? Temperature { get; set; }
    public int? NumPredict { get; set; }
    public int? TopK { get; set; }
    public double? TopP { get; set; }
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
    public DateTime ModifiedAt { get; set; }
    public long Size { get; set; }
    public string? Digest { get; set; }
}

public class ListModelsResponse
{
    public List<ModelInfo> Models { get; set; } = new();
}
