using System.Reactive;
using Chat.Application.Interface;
using Chat.Infrastructure.Data;
using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class NotificationRepository : INotificationRepository
{
    private readonly ChatDbContext _chatDbContext;
    public NotificationRepository(ChatDbContext chatDbContext)
    {
        _chatDbContext=chatDbContext;
    }

    public async Task AddNotification(Notifications notification)
    {
        await _chatDbContext.Notifications.AddAsync(notification);
    }

    public async Task<Notifications?> ViewNotificationById(int id)
    {
        
         return await _chatDbContext.Notifications.FirstOrDefaultAsync(n=>n.Id==id);
    }

    public async Task<List<Notifications>> ViewUsersNotifications(int userId)
    {
        return await _chatDbContext.Notifications.Where(n=>n.ReceiverId==userId).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _chatDbContext.SaveChangesAsync();
    }
}