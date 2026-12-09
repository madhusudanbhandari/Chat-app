using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class FolderRepository : IFolderRepository
{
    private readonly ChatDbContext _chatDbContext;
    public FolderRepository(ChatDbContext chatDbContext)
    {
        _chatDbContext=chatDbContext;
    }

    public async Task AddFolder(Folder folder)
    {
        await _chatDbContext.Folders.AddAsync(folder);
    }

    public async Task<Folder?> ViewFolderById(int id,int ownerId)
    {
       return await _chatDbContext.Folders
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(f=>f.Id==id && f.OwnerId==ownerId);
    } 

    public async Task<List<Folder>> ViewAllFoldersByUserId(int userId)
    {
        return await _chatDbContext.Folders
                                   .Where(f=>f.OwnerId==userId)
                                   .ToListAsync();
    }

    public async Task DeleteFolder(int id)
    {
        var folder=await _chatDbContext.Folders.FirstOrDefaultAsync(f=>f.Id==id);
        if (folder == null)
        {
            throw new Exception("Cannot find the folder");
        }
        _chatDbContext.Folders.Remove(folder);
    }

    public async Task SaveChangesAsync()
    {
        await _chatDbContext.SaveChangesAsync();
    }
}