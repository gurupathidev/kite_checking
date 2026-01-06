namespace McpClient.Api.Models.Mcp;

public class McpResource
{
    public string Uri { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? MimeType { get; set; }
}

public class McpResourceContent
{
    public string Uri { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public string? Text { get; set; }
    public string? Blob { get; set; }
}

public class ListResourcesResult
{
    public List<McpResource> Resources { get; set; } = new();
    public string? NextCursor { get; set; }
}

public class ReadResourceResult
{
    public List<McpResourceContent> Contents { get; set; } = new();
}
