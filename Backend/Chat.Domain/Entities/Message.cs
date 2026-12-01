namespace Chat.Domain.Entities;

public class Message
{
    public int Id{get;set;}
    public int SenderId{get;set;}
    public int ReceiverId{get;set;}
    public User? User{get;set;}
    public string Content{get;set;}=string.Empty;
}