namespace Chat.Application.Interface;

public interface IFileStorageService
{
    public Task UploadAsync(
        string objectKey,
        long size,
        Stream FileStream,
        string ContentType,
        CancellationToken cancellationToken=default

    );

    public Task DownloadAsync(
        string objectKey,
        Stream destination,
        CancellationToken cancellationToken=default
    );

    public Task DeleteAsync(
        string objectKey,
        CancellationToken cancellationToken=default
    );

    public Task<bool> ExistsAsync(
        string objectKey,
        CancellationToken cancellationToken=default
    );
}