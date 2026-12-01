using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class MessageService:IMessageService
{
    private readonly IMessageRepository _messageRepository;

    public MessageService(IMessageRepository messageRepository)
    {
        _messageRepository=messageRepository;
    }

    public async Task SendMessage(int senderId,SendMessageDto dto)
    {
        var message=new Message
        {
            SenderId=senderId,
            ReceiverId=dto.ReceiverId,
            Content=dto.Content
        };

        await _messageRepository.SendMessage(message);
        await _messageRepository.SaveChangesAsync();

        
    }

    public async Task<List<ViewMessageDto>> ReadMessage(int receiverId)
    {
        var messages=await _messageRepository.ReadReceivedMessages(receiverId);

        return messages.Select(message=>new ViewMessageDto
        {
            SenderId=message.SenderId,
            Content=message.Content
        }).ToList();

        
    }



}