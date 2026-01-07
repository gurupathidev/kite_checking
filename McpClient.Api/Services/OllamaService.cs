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
    private readonly string _baseUrl;

    public OllamaService(IConfiguration configuration, ILogger<OllamaService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        _baseUrl = _configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
        _defaultModel = _configuration["Ollama:DefaultModel"] ?? "gpt-oss:20b";
        
        _ollamaClient = new OllamaApiClient(_baseUrl);
        _logger.LogInformation("Ollama client initialized with base URL: {BaseUrl}, default model: {Model}", 
            _baseUrl, _defaultModel);
    }

    public async Task<ChatResponse> SendChatAsync(Models.Ollama.ChatRequest request)
    {
        try
        {
            var model = string.IsNullOrEmpty(request.Model) ? _defaultModel : request.Model;
            
            _logger.LogInformation("Preparing chat request for model: {Model}, message count: {Count}", 
                model, request.Messages.Count);
            
            var chatRequest = new OllamaSharp.Models.Chat.ChatRequest
            {
                Model = model,
                Messages = request.Messages.Select(m => new Message(
                    ConvertToChatRole(m.Role),
                    m.Content
                )).ToList()
            };

            _logger.LogInformation("Sending non-streaming chat request to Ollama");

            ChatDoneResponseStream? lastResponse = null;
            
            try
            {
                await foreach (var response in _ollamaClient.Chat(chatRequest))
                {
                    if (response != null)
                    {
                        lastResponse = response as ChatDoneResponseStream;
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to connect to Ollama at {BaseUrl}", _baseUrl);
                throw new HttpRequestException($"Cannot connect to Ollama. Please ensure Ollama is running at {_baseUrl}. Error: {ex.Message}", ex);
            }

            if (lastResponse == null)
            {
                _logger.LogWarning("No response received from Ollama");
                throw new Exception("No response received from Ollama. The model may have failed to generate a response.");
            }

            _logger.LogInformation("Chat request completed successfully");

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
        catch (HttpRequestException)
        {
            throw; // Re-throw HTTP exceptions as-is
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in SendChatAsync");
            throw new Exception($"Error communicating with Ollama: {ex.Message}", ex);
        }
    }

    public async IAsyncEnumerable<ChatResponse> StreamChatAsync(Models.Ollama.ChatRequest request)
    {
        var model = string.IsNullOrEmpty(request.Model) ? _defaultModel : request.Model;
        
        _logger.LogInformation("Starting streaming chat for model: {Model}", model);
        
        var chatRequest = new OllamaSharp.Models.Chat.ChatRequest
        {
            Model = model,
            Messages = request.Messages.Select(m => new Message(
                ConvertToChatRole(m.Role),
                m.Content
            )).ToList()
        };

        int chunkCount = 0;
        
        await foreach (var chunk in _ollamaClient.Chat(chatRequest))
        {
            if (chunk != null)
            {
                chunkCount++;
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
        
        _logger.LogInformation("Streaming completed. Total chunks: {Count}", chunkCount);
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
