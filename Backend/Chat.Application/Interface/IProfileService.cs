using Chat.Application.Dtos;

namespace Chat.Application.Interface;

public interface IProfileService
{
    public Task<ViewProfileDto> SetProfile(int userId,SetProfileDto dto);
    public Task<ViewProfileDto?> ViewMyProfile(int id);

    public Task<ViewProfileDto?> UpdateMyProfile(int id,UpdateProfileDto dto);
}