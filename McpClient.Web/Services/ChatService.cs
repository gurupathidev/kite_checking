using System.Net.Http.Json;
using System.Text.Json;
using McpClient.Web.Models;

namespace McpClient.Web.Services;

public class ChatService
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _messages = new();

    public event Action? OnMessagesChanged;

    public ChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public List<ChatMessage> GetMessages() => _messages;

    public void AddUserMessage(string content)
    {
        _messages.Add(new ChatMessage
        {
            Role = "user",
            Content = content,
            Timestamp = DateTime.Now
        });
        OnMessagesChanged?.Invoke();
    }

    public async Task<string> SendMessageAsync(string content, string model)
    {
        AddUserMessage(content);

        var request = new ChatRequest
        {
            Model = model,
            Messages = _messages.Select(m => new ChatMessage
            {
                Role = m.Role,
                Content = m.Content
            }).ToList(),
            Stream = false
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/chat/send", request);
            response.EnsureSuccessStatusCode();

            var chatResponse = await response.Content.ReadFromJsonAsync<ChatResponse>();
            
            if (chatResponse?.Message != null)
            {
                _messages.Add(new ChatMessage
                {
                    Role = chatResponse.Message.Role,
                    Content = chatResponse.Message.Content,
                    Timestamp = DateTime.Now
                });
                OnMessagesChanged?.Invoke();
                return chatResponse.Message.Content;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending message: {ex.Message}");
            throw;
        }

        return string.Empty;
    }

    public async IAsyncEnumerable<string> StreamMessageAsync(string content, string model)
    {
        AddUserMessage(content);

        var request = new ChatRequest
        {
            Model = model,
            Messages = _messages.Select(m => new ChatMessage
            {
                Role = m.Role,
                Content = m.Content
            }).ToList(),
            Stream = true
        };

        var assistantMessage = new ChatMessage
        {
            Role = "assistant",
            Content = string.Empty,
            Timestamp = DateTime.Now
        };
        _messages.Add(assistantMessage);
        OnMessagesChanged?.Invoke();

        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/chat/stream")
        {
            Content = JsonContent.Create(request)
        };

        using var response = await _httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (string.IsNullOrEmpty(line) || !line.StartsWith("data: "))
                continue;

            var jsonData = line.Substring(6);
            ChatResponse? chunk = null;
            
            try
            {
                chunk = JsonSerializer.Deserialize<ChatResponse>(jsonData);
            }
            catch (JsonException)
            {
                // Skip invalid JSON
                continue;
            }

            if (chunk?.Message?.Content != null)
            {
                assistantMessage.Content += chunk.Message.Content;
                OnMessagesChanged?.Invoke();
                yield return chunk.Message.Content;
            }
        }
    }

    public async Task<List<ModelInfo>> GetModelsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ModelsResponse>("api/chat/models");
            return response?.Models ?? new List<ModelInfo>();
        }
        catch
        {
            return new List<ModelInfo>();
        }
    }

    public async Task<string> GetDefaultModelAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<DefaultModelResponse>("api/chat/default-model");
            return response?.Model ?? "gpt-oss:20b";
        }
        catch
        {
            return "gpt-oss:20b";
        }
    }

    public void ClearMessages()
    {
        _messages.Clear();
        OnMessagesChanged?.Invoke();
    }

    private class ModelsResponse
    {
        public List<ModelInfo> Models { get; set; } = new();
    }

    private class DefaultModelResponse
    {
        public string Model { get; set; } = string.Empty;
    }
}
