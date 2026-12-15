
namespace Chat.Domain.Entities;

public class Notifications
{
    public int Id{get;set;}
    public string Title{get;set;}=string.Empty;
    public string Description{get;set;}=string.Empty;
    public DateTime At{get;set;}
    public bool IsRead{get;set;}=false;
    public int SenderId{get;set;}
    public int ReceiverId{get;set;}
    public User? Sender{get;set;}
    public User? Receiver{get;set;}
}