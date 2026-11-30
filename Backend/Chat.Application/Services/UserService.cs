using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class UserService:IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository=userRepository;
    }

    public async Task<ViewUserDto> AddUser(AddUserDto dto)
    {
        var user=new User
        {
            Name=dto.Name,
            Email=dto.Email,
            Password=dto.Password
        };

        await _userRepository.AddUser(user);
        await _userRepository.SaveChangesAsync();

        return new ViewUserDto
        {
            Id=user.Id,
            Name=user.Name,
            Email=user.Email
        };
    }

    public async Task<ViewUserDto> LoginUser(LoginUserDto dto)
    {
        var user=await _userRepository.GetUserByEmail(dto.Email);

        if(user==null)  
            throw new Exception("Cannot find the user");

        if(user.Password!=dto.Password)
            throw new Exception("Passwords did not match");
    
        return new ViewUserDto
        {
            Name=user.Name,
            Email=user.Email,
            Password=user.Password
        };
    }
}