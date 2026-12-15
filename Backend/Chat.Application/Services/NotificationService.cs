using System.Security.Cryptography.X509Certificates;
using AutoMapper;
using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;
    public NotificationService(INotificationRepository repository,IMapper mapper)
    {
        _repository=repository;
        _mapper=mapper;
    }


    public async Task<ViewNotificationDto> AddNotification(int userId,SendNotificationDto dto)
    {
        var notification=new Notifications
        {
            Title=dto.Title,
            Description=dto.Description,
            ReceiverId=dto.ReceiverId,
            At=DateTime.UtcNow,
            SenderId=userId
        };

        await _repository.AddNotification(notification);
        await _repository.SaveChangesAsync();

        return _mapper.Map<ViewNotificationDto>(notification);
    }

    public async Task<ViewNotificationDto?> ViewNotificationById(int id,int userId)
    {
        var notification=await _repository.ViewNotificationById(id);

        if (notification == null)
        {
            throw new Exception("Cannot find the notification");
        }
        if (notification.ReceiverId != userId)
        {
            throw new Exception("You cannot see others notifications");
        }

        return _mapper.Map<ViewNotificationDto>(notification);
    }

     public async Task<List<ViewNotificationDto>> ViewMyNotifications(int userId)
    {
        var notifications=await _repository.ViewUsersNotifications(userId);

        return _mapper.Map<List<ViewNotificationDto>>(notifications);
    }

    public async Task MarkAsRead(int userId,int notificationId)
    {
        var notification=await _repository.ViewNotificationById(notificationId);

        if (notification == null)
        {
            throw new Exception("Cannot find the notification");
        }

        if (notification.ReceiverId != userId)
        {
            throw new Exception("You cannot read others notification");
        }

        notification.IsRead=true;
        await _repository.SaveChangesAsync();
    }
}