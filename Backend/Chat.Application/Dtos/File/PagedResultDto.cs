namespace Chat.Application.Dtos;

public class PagedResultDto<T>
{
    public List<T> Items{get;set;}=new();
    public int Page{get;set;}
    public int PageSize{get;set;}
    public int TotalCount{get;set;}
    public int TotalPages{get;set;}
    public bool HasPreviousPage=>Page>1;
    public bool HasNextPage=>Page<TotalPages;



}