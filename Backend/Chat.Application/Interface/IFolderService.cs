using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IFolderService
{
    public  Task<ViewFolderDto> AddFolder(int userId,AddFolderDto dto);

    public Task<ViewFolderDto?> ViewFolder(int id,int ownerId);
    public Task<List<ViewFolderDto>> ViewAllFolders(int userId);
    public Task <ViewFolderDto?> UpdateFolder(int userId,int folderId,UpdateFolderDto dto);
    public Task<string?> DeleteFolder(int userId,int id);

}