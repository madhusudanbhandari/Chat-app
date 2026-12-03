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

    private static ViewMessageDto MapMessage(Message message)
    {
        return new ViewMessageDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            SenderName = message.Sender.Name,
            ReceiverId = message.ReceiverId,
            ReceiverName = message.Receiver.Name,
            Content = message.Content
        };
    }

    public async Task<List<ViewMessageDto>> ReadMessage(int receiverId)
    {
        var messages=await _messageRepository.ReadReceivedMessages(receiverId);

        return messages.Select(MapMessage).ToList();

        
    }

    public async Task<List<ViewMessageDto>> ViewConversation(int myId,int withId)
    {
        var conversation=await _messageRepository.GetConversation(myId,withId);

        return conversation.Select(MapMessage).ToList();
    }



}