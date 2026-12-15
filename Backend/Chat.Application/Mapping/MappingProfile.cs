using AutoMapper;
using Chat.Domain.Entities;
using Chat.Application.Dtos;

namespace Chat.Application.Mapping;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<Folder,ViewFolderDto>();
        CreateMap<Notifications, ViewNotificationDto>();

        
    }
}