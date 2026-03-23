namespace FileManagement.Application.Common;

public sealed record FileDto(string Name, long Size, string ContentType, DateTimeOffset UploadedAt);