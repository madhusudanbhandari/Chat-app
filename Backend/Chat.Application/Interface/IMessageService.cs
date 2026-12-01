using Chat.Application.Dtos;

namespace Chat.Application.Interface;

public interface IMessageService
{
    public Task SendMessage(int senderId,SendMessageDto dto);
    public Task<List<ViewMessageDto>> ReadMessage(int receiverId);
}