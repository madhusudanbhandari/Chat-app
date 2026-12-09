
using Chat.Application.Dtos;
using Chat.Application.DTOs;

namespace Chat.Application.Interface;

public interface IFileService
{
    Task<FileDto> UploadFileAsync(
        int ownerId,
        int? folderId,
        string fileName,
        Stream fileStream,
        long size,
        string contentType,
        CancellationToken cancellationToken = default);

        Task<List<FileDto>> GetAllFilesAsync(int ownerId);

    Task<FileDto?> GetFileByIdAsync(int id, int ownerId);

    Task<List<FileDto>> GetFilesByFolderAsync(
        int folderId,
        int ownerId);

    Task DownloadFileAsync(
        int id,
        int ownerId,
        Stream destination,
        CancellationToken cancellationToken = default);

    Task RenameFileAsync(
        int id,
        int ownerId,
        string newFileName);

    Task MoveFileAsync(
        int id,
        int ownerId,
        int? folderId);

    Task DeleteFileAsync(
        int id,
        int ownerId,
        CancellationToken cancellationToken = default);

    Task<PagedResultDto<FileDto>> GetPagedFilesAsync(int ownerId, FileQueryDto dto);

}
