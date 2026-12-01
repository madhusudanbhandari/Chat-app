
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chat.Application.Dtos;
using Microsoft.Extensions.Configuration;

namespace Chat.Application.Service;

public class AiChatService : IAiChatService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiChatService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<AiChatResponse> GetResponseAsync(
        AiChatRequest request,
        CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["Open:ApiKey"];
        var selectedModel = _configuration["OpenAi:Model"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Missing OpenAI API key.");

        if (string.IsNullOrWhiteSpace(selectedModel))
            throw new InvalidOperationException("Missing OpenAI model configuration.");

        if (string.IsNullOrWhiteSpace(request.Message))
            throw new ArgumentException("Message cannot be empty.");

        var payload = new
        {
            model = selectedModel,
            input = request.Message
        };

        var json = JsonSerializer.Serialize(payload);

        using var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.openai.com/v1/responses"
        );

        httpRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey.Trim());

        httpRequest.Content = content;

        using var response = await _httpClient.SendAsync(
            httpRequest,
            cancellationToken
        );

        var responseJson = await response.Content.ReadAsStringAsync(
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"OpenAI API Error: {(int)response.StatusCode} " +
                $"{response.StatusCode}. Details: {responseJson}"
            );
        }

        using var document = JsonDocument.Parse(responseJson);

        var output = document.RootElement.GetProperty("output");

        var reply = new StringBuilder();

        foreach (var item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("type", out var type) ||
                type.GetString() != "message")
            {
                continue;
            }

            if (!item.TryGetProperty("content", out var contents))
                continue;

            foreach (var messageContent in contents.EnumerateArray())
            {
                if (messageContent.TryGetProperty("type", out var contentType) &&
                    contentType.GetString() == "output_text")
                {
                    reply.Append(
                        messageContent.GetProperty("text").GetString()
                    );
                }
            }
        }

        return new AiChatResponse
        {
            Reply = reply.ToString()
        };
    }
}
