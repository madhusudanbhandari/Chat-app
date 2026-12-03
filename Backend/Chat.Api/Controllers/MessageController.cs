using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MessageController : ControllerBase
{

    private readonly IMessageService _messageService;
    public MessageController(IMessageService messageService)
    {
        _messageService=messageService;
    }

    [HttpPost("send-message")]
    public async Task<IActionResult> SendMessage(SendMessageDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
            return Unauthorized();
        }

        await _messageService.SendMessage(userId,dto);

        return Created();
        
    }

    [HttpGet("read-my-message")]
    public async Task<IActionResult> ReadMessage()
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(user,out int userId))
            return Unauthorized();
        
        var message=await _messageService.ReadMessage(userId);
        return Ok(message);
    }

    [HttpGet("view-conversation")]
    public async Task<IActionResult> ViewConversation(int withId)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        if(!int.TryParse(user,out int myId))
        {
            return Unauthorized();
        }

        var  conversation=await _messageService.ViewConversation(myId,withId);

        return Ok(conversation);


    }
}