namespace FileManagement.Application.Common;

public sealed record DownloadedFile(string Name, string ContentType, Stream Content);