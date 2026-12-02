using System.Text.Json.Serialization;

namespace Chat.Domain.Entities;

public class Comments
{
    public int Id{get;set;}
    public string Comment{get;set;}=string.Empty;

    public int CommenterId{get;set;}
    
    public User? User{get;set;}
    public int PostId{get;set;}

    [JsonIgnore]
    public Posts? Posts{get;set;}
}