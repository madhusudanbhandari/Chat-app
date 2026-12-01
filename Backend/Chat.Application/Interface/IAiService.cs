using Chat.Application.Dtos;

namespace Chat.Application.Service;

public interface IAiChatService
{
    public  Task<AiChatResponse> GetResponseAsync(AiChatRequest request,CancellationToken cancellation=default);
}