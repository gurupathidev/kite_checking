using Microsoft.AspNetCore.Mvc;
using McpClient.Api.Models.Mcp;
using McpClient.Api.Services;

namespace McpClient.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class McpController : ControllerBase
{
    private readonly McpClientService _mcpService;
    private readonly ILogger<McpController> _logger;

    public McpController(McpClientService mcpService, ILogger<McpController> logger)
    {
        _mcpService = mcpService;
        _logger = logger;
    }

    [HttpGet("servers")]
    public ActionResult<Dictionary<string, McpServerConfig>> GetServers()
    {
        return Ok(_mcpService.GetConfiguredServers());
    }

    [HttpPost("connect/{serverName}")]
    public async Task<ActionResult<InitializeResult>> Connect(string serverName)
    {
        try
        {
            var result = await _mcpService.ConnectToServerAsync(serverName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error connecting to server: {ServerName}", serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{serverName}/resources")]
    public async Task<ActionResult<ListResourcesResult>> ListResources(string serverName)
    {
        try
        {
            var result = await _mcpService.ListResourcesAsync(serverName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing resources for server: {ServerName}", serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{serverName}/resources/read")]
    public async Task<ActionResult<ReadResourceResult>> ReadResource(
        string serverName, 
        [FromQuery] string uri)
    {
        try
        {
            var result = await _mcpService.ReadResourceAsync(serverName, uri);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading resource {Uri} from server: {ServerName}", uri, serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{serverName}/tools")]
    public async Task<ActionResult<ListToolsResult>> ListTools(string serverName)
    {
        try
        {
            var result = await _mcpService.ListToolsAsync(serverName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing tools for server: {ServerName}", serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{serverName}/tools/call")]
    public async Task<ActionResult<CallToolResult>> CallTool(
        string serverName,
        [FromBody] CallToolRequest request)
    {
        try
        {
            var result = await _mcpService.CallToolAsync(serverName, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling tool {ToolName} on server: {ServerName}", 
                request.Name, serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{serverName}/prompts")]
    public async Task<ActionResult<ListPromptsResult>> ListPrompts(string serverName)
    {
        try
        {
            var result = await _mcpService.ListPromptsAsync(serverName);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing prompts for server: {ServerName}", serverName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{serverName}/prompts/get")]
    public async Task<ActionResult<GetPromptResult>> GetPrompt(
        string serverName,
        [FromBody] GetPromptRequest request)
    {
        try
        {
            var result = await _mcpService.GetPromptAsync(serverName, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting prompt {PromptName} from server: {ServerName}", 
                request.Name, serverName);
            return BadRequest(new { error = ex.Message });
        }
    }
}
