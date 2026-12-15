
namespace Chat.Application.Dtos;

public class ViewNotificationDto
{
    public string Title{get;set;}=string.Empty;
    public string Description{get;set;}=string.Empty;
    public DateTime At{get;set;}
    public bool IsRead{get;set;}
    public int SenderId{get;set;}

}