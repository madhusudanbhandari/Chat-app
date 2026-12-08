namespace Chat.Domain.Entities;

public class Folder
{
    public int Id{get;set;}
    public string FolderName{get;set;}=string.Empty;
    public int OwnerId{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime UpdatedAt{get;set;}
    public  ICollection<Files> Files{get;set;}=new List<Files>();
}