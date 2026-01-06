using OllamaSharp;
using OllamaSharp.Models;
using OllamaSharp.Models.Chat;
using McpClient.Api.Models.Ollama;

namespace McpClient.Api.Services;

public class OllamaService
{
    private readonly OllamaApiClient _ollamaClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OllamaService> _logger;
    private readonly string _defaultModel;

    public OllamaService(IConfiguration configuration, ILogger<OllamaService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        var baseUrl = _configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
        _defaultModel = _configuration["Ollama:DefaultModel"] ?? "gpt-oss:20b";
        
        _ollamaClient = new OllamaApiClient(baseUrl);
        _logger.LogInformation("Ollama client initialized with base URL: {BaseUrl}, default model: {Model}", 
            baseUrl, _defaultModel);
    }

    public async Task<ChatResponse> SendChatAsync(Models.Ollama.ChatRequest request)
    {
        try
        {
            var model = string.IsNullOrEmpty(request.Model) ? _defaultModel : request.Model;
            
            var chatRequest = new OllamaSharp.Models.Chat.ChatRequest
            {
                Model = model,
                Messages = request.Messages.Select(m => new Message(
                    ConvertToChatRole(m.Role),
                    m.Content
                )).ToList()
            };

            _logger.LogInformation("Sending chat request to Ollama with model: {Model}", model);

            ChatDoneResponseStream? lastResponse = null;
            
            await foreach (var response in _ollamaClient.Chat(chatRequest))
            {
                if (response != null)
                {
                    lastResponse = response as ChatDoneResponseStream;
                }
            }

            return new ChatResponse
            {
                Model = model,
                Message = new Models.Ollama.ChatMessage
                {
                    Role = lastResponse?.Message?.Role.ToString().ToLower() ?? "assistant",
                    Content = lastResponse?.Message?.Content ?? string.Empty
                },
                Done = lastResponse?.Done ?? true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending chat request to Ollama");
            throw;
        }
    }

    public async IAsyncEnumerable<ChatResponse> StreamChatAsync(Models.Ollama.ChatRequest request)
    {
        var model = string.IsNullOrEmpty(request.Model) ? _defaultModel : request.Model;
        
        var chatRequest = new OllamaSharp.Models.Chat.ChatRequest
        {
            Model = model,
            Messages = request.Messages.Select(m => new Message(
                ConvertToChatRole(m.Role),
                m.Content
            )).ToList()
        };

        _logger.LogInformation("Starting streaming chat with model: {Model}", model);

        await foreach (var chunk in _ollamaClient.Chat(chatRequest))
        {
            if (chunk != null)
            {
                yield return new ChatResponse
                {
                    Model = model,
                    Message = new Models.Ollama.ChatMessage
                    {
                        Role = chunk.Message?.Role.ToString().ToLower() ?? "assistant",
                        Content = chunk.Message?.Content ?? string.Empty
                    },
                    Done = chunk is ChatDoneResponseStream doneStream && doneStream.Done
                };
            }
        }
    }

    public async Task<Models.Ollama.ListModelsResponse> ListModelsAsync()
    {
        try
        {
            var models = await _ollamaClient.ListLocalModels();
            
            return new Models.Ollama.ListModelsResponse
            {
                Models = models.Select(m => new Models.Ollama.ModelInfo
                {
                    Name = m.Name ?? string.Empty,
                    ModifiedAt = m.ModifiedAt,
                    Size = m.Size,
                    Digest = m.Digest
                }).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing Ollama models");
            throw;
        }
    }

    public string GetDefaultModel() => _defaultModel;

    private ChatRole ConvertToChatRole(string role)
    {
        return role.ToLower() switch
        {
            "system" => ChatRole.System,
            "user" => ChatRole.User,
            "assistant" => ChatRole.Assistant,
            _ => ChatRole.User
        };
    }
}
