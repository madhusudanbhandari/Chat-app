using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Chat.Application.Dtos;
using Chat.Application.DTOs.Auth;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Chat.Application.Service;

public class UserService:IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtSettings _jwtSettings;

    public UserService(IUserRepository userRepository, IOptions<JwtSettings> jwtSettings)
    {
        _userRepository=userRepository;
        _jwtSettings= jwtSettings.Value;
    }

    public async Task<ViewUserDto> AddUser(AddUserDto dto)
    {
        var user=new User
        {
            Name=dto.Name,
            Email=dto.Email,
            Password=BCrypt.Net.BCrypt.HashPassword(dto.Password)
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

        if(!BCrypt.Net.BCrypt.Verify(dto.Password,user.Password))
            throw new Exception("Passwords did not match");
    
        return new ViewUserDto
        {
            Name=user.Name,
            Email=user.Email,
            Password=user.Password,
            Token=GenerateToken(user)
        };
    }

    private string  GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var expiresAt = DateTime.UtcNow.AddMinutes(
            _jwtSettings.ExpiryMinutes
        );

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return tokenString;
    }

}