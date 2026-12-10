
using System.Security.Principal;
using Chat.Application.Dtos;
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
    private readonly ICacheService _cacheService;

    public FileService(
        IFileRepository fileRepository,
        IFolderRepository folderRepository,
        IFileStorageService fileStorage,
        ILogger<FileService> logger,
        ICacheService cacheService)
    {
        _fileRepository = fileRepository;
        _folderRepository = folderRepository;
        _fileStorage = fileStorage;
        _logger = logger;
        _cacheService=cacheService;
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

    private static string GetFileCacheKey(int ownerId, int fileId)
    {
        return $"File:{ownerId}:{fileId}";

    }

public async Task<List<FileDto>> GetAllFilesAsync(int ownerId)
{
    var files = await _fileRepository.GetAllByOwnerAsync(ownerId);

    return files.Select(MapToDto).ToList();
}

public async Task<FileDto?> GetFileByIdAsync(int id, int ownerId)
{
    var cacheKey=GetFileCacheKey(ownerId,id);

    var cachedFile=await _cacheService.GetAsync<FileDto>(cacheKey);

    if (cachedFile != null)
    {
        _logger.LogInformation(
            "File {FileId} retrieved from Redis cache",
            id);

        return cachedFile;
    }

    var file = await _fileRepository.GetByIdAsync(id, ownerId);

    if (file==null)
        return null;

    var fileDto=MapToDto(file);

    await _cacheService.SetAsync(cacheKey,fileDto,TimeSpan.FromMinutes(5));

    _logger.LogInformation(
       "File {FileId} retrieved from PostgreSQL and cached",
        id);

    return fileDto;

}

public async Task<List<FileDto>> GetFilesByFolderAsync(
    int folderId,
    int ownerId)
{
    var folder = await _folderRepository.ViewFolderById(
        folderId, ownerId);

    if (folder == null)
        throw new KeyNotFoundException("Folder not found.");

    var files = await _fileRepository.GetByFolderAsync(
        folderId, ownerId);

    return files.Select(MapToDto).ToList();
}

public async Task DownloadFileAsync(
    int id,
    int ownerId,
    Stream destination,
    CancellationToken cancellationToken = default)
{
    var file = await _fileRepository.GetByIdAsync(id, ownerId);

    if (file == null)
        throw new KeyNotFoundException("File not found.");

    await _fileStorage.DownloadAsync(
        file.StorageKey,
        destination,
        cancellationToken);
}

public async Task RenameFileAsync(
    int id,
    int ownerId,
    string newFileName)
{
    if (string.IsNullOrWhiteSpace(newFileName))
        throw new ArgumentException("File name is required.");

    newFileName = Path.GetFileName(newFileName.Trim());

    if (string.IsNullOrWhiteSpace(newFileName))
        throw new ArgumentException("Invalid file name.");

    var file = await _fileRepository.GetByIdAsync(id, ownerId);

    if (file == null)
        throw new KeyNotFoundException("File not found.");

    file.FileName = newFileName;

    await _fileRepository.SaveChangesAsync();

    await _cacheService.RemoveAsync(
    GetFileCacheKey(ownerId, id));
}

public async Task MoveFileAsync(
    int id,
    int ownerId,
    int? folderId)
{
    var file = await _fileRepository.GetByIdAsync(id, ownerId);

    if (file == null)
        throw new KeyNotFoundException("File not found.");

    if (folderId.HasValue)
    {
        var folder = await _folderRepository.ViewFolderById(
            folderId.Value, ownerId);

        if (folder == null)
            throw new KeyNotFoundException(
                "Destination folder not found.");
    }

    file.FolderId = folderId;

    await _fileRepository.SaveChangesAsync();

    await _cacheService.RemoveAsync(
    GetFileCacheKey(ownerId, id));
}

public async Task DeleteFileAsync(
    int id,
    int ownerId,
    CancellationToken cancellationToken = default)
{
    var file = await _fileRepository.GetByIdAsync(id, ownerId);

    if (file == null)
        throw new KeyNotFoundException("File not found.");

    await _fileStorage.DeleteAsync(
        file.StorageKey,
        cancellationToken);

    _fileRepository.Delete(file);

    await _fileRepository.SaveChangesAsync();
    await _cacheService.RemoveAsync(
    GetFileCacheKey(ownerId, id));
}

private static FileDto MapToDto(Files file)
{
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

public async Task<PagedResultDto<FileDto>> GetPagedFilesAsync(int ownerId, FileQueryDto query)
    {
     if (query.PageNo < 1)
        query.PageNo = 1;

    if (query.PageSize < 1)
        query.PageSize = 20;

    if (query.PageSize > 100)
        query.PageSize = 100;

    if (query.FromDate.HasValue &&
        query.ToDate.HasValue &&
        query.FromDate > query.ToDate)
    {
        throw new ArgumentException(
            "FromDate cannot be later than ToDate.");
    }

    var (files, totalCount) =
        await _fileRepository.GetPagedFilesAsync(ownerId, query);

    var totalPages = (int)Math.Ceiling(
        totalCount / (double)query.PageSize);

    return new PagedResultDto<FileDto>
    {
        Items = files.Select(MapToDto).ToList(),
        Page = query.PageNo,
        PageSize = query.PageSize,
        TotalCount = totalCount,
        TotalPages = totalPages
    };


    }
}
