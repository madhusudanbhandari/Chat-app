
namespace Chat.Application.DTOs;

public class FileDto
{
    public int Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public long Size { get; set; }

    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; }

    public int OwnerId { get; set; }

    public int? FolderId { get; set; }
}
