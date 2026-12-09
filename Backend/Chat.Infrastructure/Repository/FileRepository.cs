using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class FileRepository : IFileRepository
{
    private readonly ChatDbContext _context;
    public FileRepository(ChatDbContext context)
    {
        _context=context;
    }

    public async Task AddAsync(Files file)
    {
        await _context.Files.AddAsync(file);
    }

    public async Task<Files?> GetByIdAsync(int fileId,int ownerId)
    {
        var file=await _context.Files.FirstOrDefaultAsync(f=>f.Id==fileId && f.OwnerId==ownerId);
        return file;
    }

    public async Task<List<Files>> GetAllByOwnerAsync(int id)
    {
        var files=await _context.Files
                            .AsNoTracking()
                            .OrderByDescending(f=>f.UploadedAt)
                            .Where(f=>f.Id==id)
                            .ToListAsync();

        return files;
    }

    public async Task<List<Files>> GetByFolderAsync(int folderId,int ownerId)
    {
        var file=await _context.Files
                                .Where(f=>f.FolderId==folderId && f.OwnerId==ownerId)
                                .AsNoTracking()
                                .ToListAsync();
        return file;


    }

    public void Delete(Files file)
    {
         _context.Files.Remove(file);
    }
    
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }


    
public async Task<(List<Files> Items, int TotalCount)>  GetPagedFilesAsync(
    int ownerId,
    FileQueryDto query)
{
    var filesQuery = _context.Files
        .AsNoTracking()
        .Where(f => f.OwnerId == ownerId);

    if (!string.IsNullOrWhiteSpace(query.Search))
    {
        var search = query.Search.Trim();

        filesQuery = filesQuery.Where(f =>
            EF.Functions.ILike(f.FileName, $"%{search}%"));
    }

    if (!string.IsNullOrWhiteSpace(query.Extension))
    {
        var extension = query.Extension.Trim().TrimStart('.');

        filesQuery = filesQuery.Where(f =>
            f.FileName.EndsWith("." + extension));
    }

    if (query.FolderId.HasValue)
    {
        filesQuery = filesQuery.Where(f =>
            f.FolderId == query.FolderId.Value);
    }

    if (query.FromDate.HasValue)
    {
        filesQuery = filesQuery.Where(f =>
            f.UploadedAt >= query.FromDate.Value);
    }

    if (query.ToDate.HasValue)
    {
        filesQuery = filesQuery.Where(f =>
            f.UploadedAt <= query.ToDate.Value);
    }

    var totalCount = await filesQuery.CountAsync();

IOrderedQueryable<Files> orderedQuery =
    query.SortBy.ToLowerInvariant() switch
    {
        "filename" => query.SortOrder.ToLowerInvariant() == "asc"
            ? filesQuery.OrderBy(f => f.FileName)
            : filesQuery.OrderByDescending(f => f.FileName),

        "size" => query.SortOrder.ToLowerInvariant() == "asc"
            ? filesQuery.OrderBy(f => f.Size)
            : filesQuery.OrderByDescending(f => f.Size),

        "uploadedat" => query.SortOrder.ToLowerInvariant() == "asc"
            ? filesQuery.OrderBy(f => f.UploadedAt)
            : filesQuery.OrderByDescending(f => f.UploadedAt),

        _ => filesQuery.OrderByDescending(f => f.UploadedAt)
    };

orderedQuery = orderedQuery.ThenBy(f => f.Id);

var items = await orderedQuery
    .Skip((query.PageNo - 1) * query.PageSize)
    .Take(query.PageSize)
    .ToListAsync();

return (items, totalCount);
}

}