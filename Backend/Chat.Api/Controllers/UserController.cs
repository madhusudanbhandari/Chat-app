using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService=userService;
    }

    [HttpPost("add-user")]
    public async Task<IActionResult> AddUser(AddUserDto dto)
    {
        var user=await _userService.AddUser(dto);
        return Ok(user);
    }

    [HttpPost("login-user")]
    public async Task<IActionResult> LoginUser(LoginUserDto dto)
    {
        var user=await _userService.LoginUser(dto);
        return Ok(user);
    }
}