
namespace Chat.Application.Dtos;

public class SendNotificationDto
{
    public string Title{get;set;}=string.Empty;
    public string Description{get;set;}=string.Empty;
    public DateTime At{get;set;}
    public int ReceiverId{get;set;}

}