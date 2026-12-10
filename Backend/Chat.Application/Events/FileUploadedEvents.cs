
namespace Chat.Application.Events;

public class FileUploadedEvent
{
    public Guid EventId { get; set; } = Guid.NewGuid();

    public int FileId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string StorageKey { get; set; } = string.Empty;

    public int UploadedBy { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
