using System.Text;
using System.Text.Json;
using McpClient.Api.Models.Mcp;

namespace McpClient.Api.Services;

public class McpClientService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<McpClientService> _logger;
    private readonly Dictionary<string, McpServerConfig> _servers = new();
    private readonly Dictionary<string, InitializeResult> _serverCapabilities = new();

    public McpClientService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<McpClientService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
        LoadServerConfigurations();
    }

    private void LoadServerConfigurations()
    {
        var serversSection = _configuration.GetSection("Mcp:Servers");
        foreach (var server in serversSection.GetChildren())
        {
            var config = new McpServerConfig
            {
                Url = server["Url"] ?? string.Empty,
                Description = server["Description"]
            };
            _servers[server.Key] = config;
        }
    }

    public Dictionary<string, McpServerConfig> GetConfiguredServers()
    {
        return _servers;
    }

    public async Task<InitializeResult> ConnectToServerAsync(string serverName)
    {
        if (!_servers.TryGetValue(serverName, out var serverConfig))
        {
            throw new ArgumentException($"Server '{serverName}' not found in configuration");
        }

        var initParams = new InitializeParams
        {
            ProtocolVersion = "2024-11-05",
            Capabilities = new ClientCapabilities
            {
                Roots = false
            },
            ClientInfo = new ClientInfo
            {
                Name = "McpClient",
                Version = "1.0.0"
            }
        };

        var result = await SendRequestAsync<InitializeParams, InitializeResult>(
            serverConfig.Url,
            "initialize",
            initParams
        );

        if (result != null)
        {
            _serverCapabilities[serverName] = result;
            
            // Send initialized notification
            await SendNotificationAsync(serverConfig.Url, "notifications/initialized");
        }

        return result ?? new InitializeResult();
    }

    public async Task<ListResourcesResult> ListResourcesAsync(string serverName)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, ListResourcesResult>(
            serverConfig.Url,
            "resources/list",
            new { }
        );

        return result ?? new ListResourcesResult();
    }

    public async Task<ReadResourceResult> ReadResourceAsync(string serverName, string resourceUri)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, ReadResourceResult>(
            serverConfig.Url,
            "resources/read",
            new { uri = resourceUri }
        );

        return result ?? new ReadResourceResult();
    }

    public async Task<ListToolsResult> ListToolsAsync(string serverName)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, ListToolsResult>(
            serverConfig.Url,
            "tools/list",
            new { }
        );

        return result ?? new ListToolsResult();
    }

    public async Task<CallToolResult> CallToolAsync(string serverName, CallToolRequest request)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, CallToolResult>(
            serverConfig.Url,
            "tools/call",
            new { name = request.Name, arguments = request.Arguments ?? new Dictionary<string, object>() }
        );

        return result ?? new CallToolResult();
    }

    public async Task<ListPromptsResult> ListPromptsAsync(string serverName)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, ListPromptsResult>(
            serverConfig.Url,
            "prompts/list",
            new { }
        );

        return result ?? new ListPromptsResult();
    }

    public async Task<GetPromptResult> GetPromptAsync(string serverName, GetPromptRequest request)
    {
        var serverConfig = GetServerConfig(serverName);
        
        var result = await SendRequestAsync<object, GetPromptResult>(
            serverConfig.Url,
            "prompts/get",
            new { name = request.Name, arguments = request.Arguments ?? new Dictionary<string, string>() }
        );

        return result ?? new GetPromptResult();
    }

    private McpServerConfig GetServerConfig(string serverName)
    {
        if (!_servers.TryGetValue(serverName, out var serverConfig))
        {
            throw new ArgumentException($"Server '{serverName}' not found");
        }
        return serverConfig;
    }

    private async Task<TResult> SendRequestAsync<TParams, TResult>(
        string serverUrl,
        string method,
        TParams parameters) where TResult : class
    {
        var request = new JsonRpcRequest
        {
            Jsonrpc = "2.0",
            Method = method,
            Params = parameters,
            Id = Guid.NewGuid().ToString()
        };

        var httpClient = _httpClientFactory.CreateClient();
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation("Sending MCP request to {Url}: {Method}", serverUrl, method);

            var response = await httpClient.PostAsync(serverUrl, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var jsonRpcResponse = JsonSerializer.Deserialize<JsonRpcResponse<TResult>>(responseJson);

            if (jsonRpcResponse?.Error != null)
            {
                _logger.LogError("MCP error: {Code} - {Message}", 
                    jsonRpcResponse.Error.Code, 
                    jsonRpcResponse.Error.Message);
                throw new Exception($"MCP error: {jsonRpcResponse.Error.Message}");
            }

            return jsonRpcResponse?.Result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending MCP request to {Url}", serverUrl);
            throw;
        }
    }

    private async Task SendNotificationAsync(string serverUrl, string method)
    {
        var notification = new JsonRpcRequest
        {
            Jsonrpc = "2.0",
            Method = method,
            Params = new { }
        };

        var httpClient = _httpClientFactory.CreateClient();
        
        try
        {
            var json = JsonSerializer.Serialize(notification);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await httpClient.PostAsync(serverUrl, content);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error sending notification to {Url}", serverUrl);
        }
    }
}
