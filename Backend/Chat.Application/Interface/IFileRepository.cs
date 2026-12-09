using Chat.Application.Dtos;
using Chat.Application.DTOs;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IFileRepository
{
    Task AddAsync(Files file);

    Task<Files?> GetByIdAsync(int id, int ownerId);

    Task<List<Files>> GetAllByOwnerAsync(int ownerId);

    Task<List<Files>> GetByFolderAsync(int folderId, int ownerId);

    void Delete(Files file);

    Task SaveChangesAsync();

    Task<(List<Files> Items, int TotalCount)> GetPagedFilesAsync(int ownerId,FileQueryDto queryDto);

}
