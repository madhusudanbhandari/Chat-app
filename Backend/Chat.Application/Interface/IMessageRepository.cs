using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IMessageRepository
{
    public Task SendMessage(Message message);

    public Task<Message?> ReadReceivedMessages(int receiverId);

    public Task SaveChangesAsync();

}