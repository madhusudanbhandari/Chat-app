using Chat.Domain.Entities;

namespace Chat.Application.Interface;


public interface IFolderRepository
{
    public Task AddFolder(Folder folder);
    public Task<Folder?> ViewFolderById(int id, int ownerId);
    public Task<List<Folder>> ViewAllFoldersByUserId(int userId);
    public Task DeleteFolder(int id);
    public Task SaveChangesAsync();

}