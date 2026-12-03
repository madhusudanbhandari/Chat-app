using Chat.Domain.Entities;

namespace Chat.Application.Dtos;

public class ViewPostDto
{
    public int Id{get;set;}
    public string Content{get;set;}=string.Empty;
    public string ImageUrl{get;set;}=string.Empty;
    public int UserId{get;set;}
    public string? UserName{get;set;}
    public ICollection<Likes> Likes{get;set;}=new List<Likes>();
    public ICollection<Comments> Comments{get;set;}=new List<Comments>();

}