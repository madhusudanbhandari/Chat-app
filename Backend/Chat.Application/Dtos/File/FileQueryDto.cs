namespace Chat.Application.Dtos;

public class FileQueryDto
{
    public int PageNo{get;set;}
    public int PageSize{get;set;}
    public string? Search{get;set;}
    public string? Extension{get;set;}
    public int? FolderId{get;set;}
    public DateTime? FromDate{get;set;}
    public DateTime? ToDate{get;set;}
    public  string SortBy{get;set;}="uploadedAt";
    public string SortOrder{get;set;}="Desc";

}