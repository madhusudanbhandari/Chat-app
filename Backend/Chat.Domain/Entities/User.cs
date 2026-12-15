namespace Chat.Domain.Entities;

public class User
{
    public int Id{get;set;}
    public string Name{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public string Password{get;set;}=string.Empty;
    public UserProfile? Profile{get;set;}
    public ICollection<Message> SentMessages {get;set;}=new List<Message>();
    public ICollection<Message> ReceivedMessages {get;set;}=new List<Message>();
    public ICollection<Notifications> Notifications{get;set;}=new List<Notifications>();

}