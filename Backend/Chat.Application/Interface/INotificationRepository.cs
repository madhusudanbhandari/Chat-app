using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface INotificationRepository
{
    public Task AddNotification(Notifications notification);
    public Task<Notifications> ViewNotificationById(int id);
    public Task<List<Notifications>> ViewUsersNotifications(int userId);
    public Task SaveChangesAsync();
}