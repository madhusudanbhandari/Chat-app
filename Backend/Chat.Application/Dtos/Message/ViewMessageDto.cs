namespace Chat.Application.Dtos;

public class ViewMessageDto
{
    public int SenderId{get;set;}
    public string Content{get;set;}=string.Empty;
}