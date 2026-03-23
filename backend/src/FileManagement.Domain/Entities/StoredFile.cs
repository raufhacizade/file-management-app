namespace FileManagement.Domain.Entities;

using FileManagement.Domain.Exceptions;

public sealed class StoredFile
{
    public string Name { get; }
    public long Size { get; }
    public string ContentType { get; }
    public DateTimeOffset UploadedAt { get; }

    public StoredFile(string name, long size, string contentType, DateTimeOffset uploadedAt)
    {
        Name = NormalizeFileName(name);

        if (size < 0)
        {
            throw new DomainValidationException("File size cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new DomainValidationException("Content type is required.");
        }

        Size = size;
        ContentType = contentType.Trim();
        UploadedAt = uploadedAt;
    }

    public static string NormalizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new DomainValidationException("File name is required.");
        }

        var trimmed = fileName.Trim().Replace('\\', '/');
        var segments = trimmed.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var baseName = segments.Length == 0 ? trimmed : segments[^1];

        if (string.IsNullOrWhiteSpace(baseName))
        {
            throw new DomainValidationException("File name is invalid.");
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(baseName
            .Select(ch => invalidChars.Contains(ch) ? '_' : ch)
            .ToArray());

        if (sanitized is "." or "..")
        {
            throw new DomainValidationException("File name is invalid.");
        }

        return sanitized;
    }
}