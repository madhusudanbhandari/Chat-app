using System.Text.Json.Serialization;

namespace Chat.Domain.Entities;

public class Likes
{
    public int Id{get;set;}
    public int LikedBy{get;set;}
    public User? User{get;set;}
    public int PostId{get;set;}

    [JsonIgnore]
    public Posts? posts{get;set;}

}