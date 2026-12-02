namespace Chat.Application.Interface;

public interface IImageStorageService
{
    public Task<string> UploadImageAsync(
            Stream fileStream,
            string fileName,
            CancellationToken cancellationToken=default
    );
}