
using Chat.Application.DTOs;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Chat.Application.Service;

public class FileService : IFileService
{
    private readonly IFileRepository _fileRepository;
    private readonly IFolderRepository _folderRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<FileService> _logger;

    public FileService(
        IFileRepository fileRepository,
        IFolderRepository folderRepository,
        IFileStorageService fileStorage,
        ILogger<FileService> logger)
    {
        _fileRepository = fileRepository;
        _folderRepository = folderRepository;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<FileDto> UploadFileAsync(
        int ownerId,
        int? folderId,
        string fileName,
        Stream fileStream,
        long size,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        if (fileStream == null || !fileStream.CanRead)
            throw new ArgumentException("Invalid file stream.");

        if (size < 0)
            throw new ArgumentException("Invalid file size.");

        fileName = Path.GetFileName(fileName);

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Invalid file name.");

        contentType = string.IsNullOrWhiteSpace(contentType)
            ? "application/octet-stream"
            : contentType;

        if (folderId.HasValue)
        {
            var folder = await _folderRepository.ViewFolderById(
                folderId.Value,
                ownerId);

            if (folder == null)
                throw new KeyNotFoundException(
                    "Folder not found or you don't have access to it.");
        }

        string storageKey = $"files/{Guid.NewGuid():N}";

        await _fileStorage.UploadAsync(
            storageKey,
            size,
            fileStream,
            contentType,
            cancellationToken);

        var file = new Files
        {
            FileName = fileName,
            StorageKey = storageKey,
            Size = size,
            ContentType = contentType,
            UploadedAt = DateTime.UtcNow,
            OwnerId = ownerId,
            FolderId = folderId
        };

        try
        {
            await _fileRepository.AddAsync(file);
            await _fileRepository.SaveChangesAsync();
        }
        catch (Exception)
        {
            try
            {
                await _fileStorage.DeleteAsync(
                    storageKey,
                    CancellationToken.None);
            }
            catch (Exception cleanupException)
            {
                _logger.LogError(
                    cleanupException,
                    "Failed to clean up MinIO object {StorageKey}",
                    storageKey);
            }

            throw;
        }

        return new FileDto
        {
            Id = file.Id,
            FileName = file.FileName,
            Size = file.Size,
            ContentType = file.ContentType,
            UploadedAt = file.UploadedAt,
            OwnerId = file.OwnerId,
            FolderId = file.FolderId
        };
    }
}
