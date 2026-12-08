namespace Chat.Application.Dtos;

public class ViewFolderDto
{
    public int Id{get;set;}
    public string FolderName{get;set;}=string.Empty;
    public int OwnerId{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime UpdatedAt{get;set;}
}