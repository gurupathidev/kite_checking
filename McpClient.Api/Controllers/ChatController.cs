using Microsoft.AspNetCore.Mvc;
using McpClient.Api.Models.Ollama;
using McpClient.Api.Services;
using System.Text;
using System.Text.Json;

namespace McpClient.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly OllamaService _ollamaService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(OllamaService ollamaService, ILogger<ChatController> logger)
    {
        _ollamaService = ollamaService;
        _logger = logger;
    }

    [HttpPost("send")]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        try
        {
            _logger.LogInformation("Received chat request for model: {Model}, messages count: {Count}", 
                request.Model, request.Messages.Count);
            
            var response = await _ollamaService.SendChatAsync(request);
            
            _logger.LogInformation("Chat response completed successfully");
            return Ok(response);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error connecting to Ollama service");
            return StatusCode(503, new { 
                error = "Unable to connect to Ollama service. Please ensure Ollama is running on http://localhost:11434",
                details = ex.Message 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error sending chat message");
            return BadRequest(new { 
                error = "Error processing chat request",
                details = ex.Message,
                stackTrace = ex.StackTrace
            });
        }
    }

    [HttpPost("stream")]
    public async Task StreamMessage([FromBody] ChatRequest request)
    {
        Response.Headers.Append("Content-Type", "text/event-stream");
        Response.Headers.Append("Cache-Control", "no-cache");
        Response.Headers.Append("Connection", "keep-alive");

        try
        {
            _logger.LogInformation("Starting streaming chat for model: {Model}", request.Model);
            
            await foreach (var chunk in _ollamaService.StreamChatAsync(request))
            {
                var json = JsonSerializer.Serialize(chunk);
                var data = $"data: {json}\n\n";
                await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(data));
                await Response.Body.FlushAsync();
            }
            
            _logger.LogInformation("Streaming completed successfully");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error during streaming");
            var errorData = $"data: {{\"error\": \"Unable to connect to Ollama. Please ensure it's running.\", \"details\": \"{ex.Message}\"}}\n\n";
            await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(errorData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during streaming chat");
            var errorData = $"data: {{\"error\": \"{ex.Message.Replace("\"", "\\\"")}\"}}\n\n";
            await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(errorData));
        }
    }

    [HttpGet("models")]
    public async Task<ActionResult<ListModelsResponse>> ListModels()
    {
        try
        {
            _logger.LogInformation("Fetching list of available models");
            var models = await _ollamaService.ListModelsAsync();
            _logger.LogInformation("Found {Count} models", models.Models.Count);
            return Ok(models);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error listing models");
            return StatusCode(503, new { 
                error = "Unable to connect to Ollama service",
                details = ex.Message 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing models");
            return BadRequest(new { 
                error = "Error retrieving models",
                details = ex.Message 
            });
        }
    }

    [HttpGet("default-model")]
    public ActionResult<string> GetDefaultModel()
    {
        try
        {
            var model = _ollamaService.GetDefaultModel();
            _logger.LogInformation("Default model: {Model}", model);
            return Ok(new { model });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting default model");
            return BadRequest(new { error = ex.Message });
        }
    }
}
