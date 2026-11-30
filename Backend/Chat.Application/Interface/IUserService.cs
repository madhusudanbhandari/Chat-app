using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IUserService
{
    public Task<ViewUserDto> AddUser(AddUserDto dto);
    public Task<ViewUserDto> LoginUser(LoginUserDto dto);
}