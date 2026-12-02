using System.Text.Json.Serialization;

namespace Chat.Domain.Entities;

public class Posts
{
    public int Id{get;set;}
    public string Content{get;set;}=string.Empty;
    public string ImageUrl{get;set;}=string.Empty;
    public int UserId{get;set;}
    public User? user{get;set;}
    public ICollection<Likes> Likes{get;set;}=new List<Likes>();
    public ICollection<Comments> Comments{get;set;}=new List<Comments>();

    
}