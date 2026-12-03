using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Api.ChatHub;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMessageService _messageService;

    public ChatHub(IMessageService messageService)
    {
        _messageService=messageService;
    }

    public async Task SendMessage(SendMessageDto dto)
    {
        var userId=Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(userId,out int senderId))
        {
            throw new HubException("Invalid authentication details");
        }

        if(dto.ReceiverId<=0 || string.IsNullOrWhiteSpace(dto.Content))
        {
            throw new HubException("Invalid message details");
        }

        await _messageService.SendMessage(senderId,dto);

        var senderName=Context.User?.FindFirstValue(ClaimTypes.Name)??"User";

        var message = new
        {
            senderId,
            senderName,
            receiverId = dto.ReceiverId,
            content = dto.Content.Trim()
        };

        await Task.WhenAll(
            Clients.User(senderId.ToString())
                .SendAsync("ReceiveMessage", message),

            Clients.User(dto.ReceiverId.ToString())
                .SendAsync("ReceiveMessage", message)
        );
            
    }
}