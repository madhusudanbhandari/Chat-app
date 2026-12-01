using Chat.Application.Dtos;
using Chat.Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiChatService _aiChatService;

    public AiController(IAiChatService aiChatService)
    {
        _aiChatService=aiChatService;
    }

    [HttpPost("request")]
    public async Task<IActionResult> GenerateResponse(
            [FromBody]AiChatRequest request,
             CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            throw new Exception("Message cnnot be empty");
        }

        var response=await _aiChatService.GetResponseAsync(request,cancellationToken);

        return Ok(response);
    }

    
}
