using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _service;
    public NotificationController(INotificationService service)
    {
        _service=service;
    }


    [HttpPost("notification")]
    public async Task<IActionResult> AddNotification(SendNotificationDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
            return Unauthorized();
        }

        var notification=await _service.AddNotification(userId,dto);
        return Ok(notification);
    }

    [HttpGet("notification/{id}")]
    public async Task<IActionResult> ViewNotificationById(int id)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
            return Unauthorized();
        }

        var notification=await _service.ViewNotificationById(userId,id);
        return Ok(notification);
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> ViewMyNotification()
    {
       var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
            return Unauthorized();
        }

        var notification=await _service.ViewMyNotifications(userId);
        return Ok(notification); 
    }

    [HttpPatch("markAsRead")]

    public async Task<IActionResult> MarkAsRead(int id)
    {
               var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
            return Unauthorized();
        }
        await _service.MarkAsRead(userId,id);
        return Ok();
        
    }
}