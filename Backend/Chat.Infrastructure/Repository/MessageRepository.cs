using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class MessageRepository:IMessageRepository
{
    private readonly ChatDbContext _context;
    public MessageRepository(ChatDbContext context)
    {
        _context=context;
    }
    public async Task SendMessage(Message message)
    {
        await _context.Messages.AddAsync(message);

    }

    public async Task<List<Message>> ReadReceivedMessages(int receiverId)
    {
        var messages=await _context.Messages.Where(m=>m.ReceiverId==receiverId || m.SenderId==receiverId)
                    .Include(m=>m.Sender)
                    .Include(m=>m.Receiver)
                    .AsNoTracking()
                    .OrderBy(m=>m.Id)
                    .ToListAsync();
        
        return messages;
    }
    
    public async Task<List<Message>> GetConversation(int myId,int withId)
    {
        var messages=await _context.Messages.Where(m=>m.SenderId==myId && m.ReceiverId==withId || m.SenderId==withId && m.ReceiverId==myId)
                                            .Include(m=>m.Sender)
                                            .Include(m=>m.Receiver)
                                            .AsNoTracking()
                                            .OrderBy(m=>m.Id)
                                            .ToListAsync();
        
        return messages;
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    
}