using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IMessageRepository
{
    public Task SendMessage(Message message);

    public Task<List<Message>> ReadReceivedMessages(int receiverId);
    public Task<List<Message>> GetConversation(int myId,int withId);

    public Task SaveChangesAsync();

}