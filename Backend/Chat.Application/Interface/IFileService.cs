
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
}
