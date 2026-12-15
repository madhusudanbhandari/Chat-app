using Chat.Application.Dtos;

namespace Chat.Application.Interface;

public interface INotificationService
{
    public Task<ViewNotificationDto> AddNotification(int userId,SendNotificationDto dto);
    public Task<ViewNotificationDto?> ViewNotificationById(int id,int userId);
    public Task<List<ViewNotificationDto>> ViewMyNotifications(int userId);
    public Task MarkAsRead(int userId,int id);
}