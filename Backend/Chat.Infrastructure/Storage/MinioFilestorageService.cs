using Chat.Application.Interface;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace Chat.Infrastructure.Storage;

public class MinioFileStorageService : IFileStorageService
{
    private readonly IMinioClient _minioClient;
    private readonly MinioSettings _minioSettings; 

    public MinioFileStorageService(
        IMinioClient minioClient,
        MinioSettings minioSettings
    )
    {
        _minioClient=minioClient;
        _minioSettings=minioSettings;
    }

    public async Task UploadAsync(string objectKey,long length, Stream FileStream, string ContentType,CancellationToken cancellationToken = default)
    {
        var args= new PutObjectArgs()
            .WithBucket(_minioSettings.BucketName)
            .WithObject(objectKey)
            .WithStreamData(FileStream)
            .WithObjectSize(length)
            .WithContentType(ContentType);


        await _minioClient.PutObjectAsync(args,cancellationToken);



    }

    public async Task DownloadAsync(
        string objectKey,
        Stream destination,
        CancellationToken cancellationToken=default

    )
    {
        var args= new GetObjectArgs()
            .WithBucket(_minioSettings.BucketName)
            .WithObject(objectKey)
            .WithCallbackStream(Stream =>
            {
                Stream.CopyTo(destination);

            });

            await _minioClient.GetObjectAsync(args,cancellationToken);
    }

    public async Task DeleteAsync(string objectKey,CancellationToken cancellationToken = default)
    {
        var args=new RemoveObjectArgs()
            .WithBucket(_minioSettings.BucketName)
            .WithObject(objectKey);
        
        await _minioClient.RemoveObjectAsync(args,cancellationToken);
    }

    public async Task<bool> ExistsAsync(string objectKey,CancellationToken cancellationToken = default)
    {
        var args=new StatObjectArgs()
            .WithBucket(_minioSettings.BucketName)
            .WithObject(objectKey);


        try
        {
            await _minioClient.StatObjectAsync(args,cancellationToken);
            return true;
        }
        catch (ObjectNotFoundException)
        {
            return false;
        }


            
    }
}