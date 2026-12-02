using Microsoft.AspNetCore.Http;

namespace Chat.Application.Dtos;

public class CreatePostDto
{
    public string Content{get;set;}=string.Empty;
    public IFormFile? ImageUrl{get;set;}

}