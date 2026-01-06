using System.Net.Http.Json;
using McpClient.Web.Models;

namespace McpClient.Web.Services;

public class McpService
{
    private readonly HttpClient _httpClient;

    public McpService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<McpServer>> GetServersAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<Dictionary<string, ServerConfig>>("api/mcp/servers");
            if (response == null) return new List<McpServer>();

            return response.Select(kvp => new McpServer
            {
                Name = kvp.Key,
                Url = kvp.Value.Url,
                Description = kvp.Value.Description,
                IsConnected = false
            }).ToList();
        }
        catch
        {
            return new List<McpServer>();
        }
    }

    public async Task<bool> ConnectToServerAsync(string serverName)
    {
        try
        {
            var response = await _httpClient.PostAsync($"api/mcp/connect/{serverName}", null);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<McpResource>> GetResourcesAsync(string serverName)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ResourcesResponse>($"api/mcp/{serverName}/resources");
            return response?.Resources ?? new List<McpResource>();
        }
        catch
        {
            return new List<McpResource>();
        }
    }

    public async Task<string> ReadResourceAsync(string serverName, string uri)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ResourceContentResponse>(
                $"api/mcp/{serverName}/resources/read?uri={Uri.EscapeDataString(uri)}");
            
            return response?.Contents?.FirstOrDefault()?.Text ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    public async Task<List<McpTool>> GetToolsAsync(string serverName)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ToolsResponse>($"api/mcp/{serverName}/tools");
            return response?.Tools ?? new List<McpTool>();
        }
        catch
        {
            return new List<McpTool>();
        }
    }

    private class ServerConfig
    {
        public string Url { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    private class ResourcesResponse
    {
        public List<McpResource> Resources { get; set; } = new();
    }

    private class ResourceContentResponse
    {
        public List<ResourceContent> Contents { get; set; } = new();
    }

    private class ResourceContent
    {
        public string? Text { get; set; }
    }

    private class ToolsResponse
    {
        public List<McpTool> Tools { get; set; } = new();
    }
}
