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


}