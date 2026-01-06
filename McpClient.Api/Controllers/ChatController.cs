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
            var response = await _ollamaService.SendChatAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending chat message");
            return BadRequest(new { error = ex.Message });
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
            await foreach (var chunk in _ollamaService.StreamChatAsync(request))
            {
                var json = JsonSerializer.Serialize(chunk);
                var data = $"data: {json}\n\n";
                await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(data));
                await Response.Body.FlushAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error streaming chat message");
            var errorData = $"data: {{\"error\": \"{ex.Message}\"}}\n\n";
            await Response.Body.WriteAsync(Encoding.UTF8.GetBytes(errorData));
        }
    }

    [HttpGet("models")]
    public async Task<ActionResult<ListModelsResponse>> ListModels()
    {
        try
        {
            var models = await _ollamaService.ListModelsAsync();
            return Ok(models);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing models");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("default-model")]
    public ActionResult<string> GetDefaultModel()
    {
        return Ok(new { model = _ollamaService.GetDefaultModel() });
    }
}
