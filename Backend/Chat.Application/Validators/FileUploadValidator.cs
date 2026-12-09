
using System.IO.Compression;
using System.Text;

namespace Chat.Application.Validation;

public static class FileUploadValidator
{
    public const long MaxFileSize = 50 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".docx",
            ".txt",
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
            ".xlsx",
            ".csv"
        };

    public static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        // Handle both Unix and Windows path separators.
        fileName = fileName.Replace('\\', '/');
        fileName = Path.GetFileName(fileName).Trim();

        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Length > 255 ||
            fileName.Any(char.IsControl))
        {
            throw new ArgumentException("Invalid file name.");
        }

        return fileName;
    }

    public static async Task<string> ValidateAsync(
        Stream stream,
        long size,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        if (size <= 0)
            throw new ArgumentException("Empty files are not allowed.");

        if (size > MaxFileSize)
            throw new ArgumentException("Maximum file size is 50 MB.");

        if (!stream.CanRead || !stream.CanSeek)
            throw new ArgumentException(
                "The uploaded file stream must be readable and seekable.");

        var extension = Path.GetExtension(fileName);

        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("File extension is not allowed.");

        var originalPosition = stream.Position;

        try
        {
            stream.Position = 0;

            // Read enough bytes to inspect common file signatures.
            byte[] header = new byte[12];

            int bytesRead = await stream.ReadAsync(
                header.AsMemory(),
                cancellationToken);

            bool valid = extension.ToLowerInvariant() switch
            {
                ".pdf" => StartsWith(header, bytesRead,
                    new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }),

                ".jpg" or ".jpeg" => StartsWith(header, bytesRead,
                    new byte[] { 0xFF, 0xD8, 0xFF }),

                ".png" => StartsWith(header, bytesRead,
                    new byte[] {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

                ".webp" => bytesRead >= 12 &&
                    StartsWith(header, 12,
                        Encoding.ASCII.GetBytes("RIFF")) &&
                    Encoding.ASCII.GetString(header, 8, 4) == "WEBP",

                ".docx" or ".xlsx" => StartsWith(header, bytesRead,
                    new byte[] { 0x50, 0x4B, 0x03, 0x04 }),

                ".txt" or ".csv" => IsTextFile(header, bytesRead),

                _ => false
            };

            if (!valid)
                throw new ArgumentException(
                    "File content does not match its extension.");

            return GetContentType(extension);
        }
        finally
        {
            stream.Position = originalPosition;
        }
    }

    private static bool StartsWith(
        byte[] data,
        int bytesRead,
        byte[] signature)
    {
        if (bytesRead < signature.Length)
            return false;

        return data.Take(signature.Length).SequenceEqual(signature);
    }

    private static bool IsTextFile(byte[] data, int length)
    {
        if (length == 0)
            return false;

        // Reject binary content containing null bytes.
        if (data.Take(length).Any(b => b == 0))
            return false;

        try
        {
            Encoding.UTF8.GetString(data, 0, length);
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",

            ".jpg" or ".jpeg" => "image/jpeg",

            ".png" => "image/png",

            ".webp" => "image/webp",

            ".docx" =>
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",

            ".xlsx" =>
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

            ".txt" => "text/plain",

            ".csv" => "text/csv",

            _ => "application/octet-stream"
        };
    }
}
