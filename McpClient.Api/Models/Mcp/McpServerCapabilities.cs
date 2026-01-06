namespace McpClient.Api.Models.Mcp;

public class InitializeParams
{
    public string ProtocolVersion { get; set; } = "2024-11-05";
    public ClientCapabilities Capabilities { get; set; } = new();
    public ClientInfo ClientInfo { get; set; } = new();
}

public class ClientCapabilities
{
    public bool Roots { get; set; } = false;
    public SamplingCapability? Sampling { get; set; }
}

public class SamplingCapability
{
}

public class ClientInfo
{
    public string Name { get; set; } = "McpClient";
    public string Version { get; set; } = "1.0.0";
}

public class InitializeResult
{
    public string ProtocolVersion { get; set; } = "2024-11-05";
    public ServerCapabilities Capabilities { get; set; } = new();
    public ServerInfo ServerInfo { get; set; } = new();
}

public class ServerCapabilities
{
    public bool? Logging { get; set; }
    public PromptsCapability? Prompts { get; set; }
    public ResourcesCapability? Resources { get; set; }
    public ToolsCapability? Tools { get; set; }
}

public class PromptsCapability
{
    public bool ListChanged { get; set; }
}

public class ResourcesCapability
{
    public bool Subscribe { get; set; }
    public bool ListChanged { get; set; }
}

public class ToolsCapability
{
    public bool ListChanged { get; set; }
}

public class ServerInfo
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
}

public class McpServerConfig
{
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
}
