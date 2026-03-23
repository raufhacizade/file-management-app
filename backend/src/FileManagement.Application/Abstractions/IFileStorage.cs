namespace FileManagement.Application.Abstractions;

using FileManagement.Application.Common;
using FileManagement.Domain.Entities;

public interface IFileStorage
{
    Task<IReadOnlyCollection<StoredFile>> ListAsync(CancellationToken cancellationToken);

    Task<StoredFile> UploadAsync(
        string fileName,
        Stream content,
        string contentType,
        long size,
        CancellationToken cancellationToken);

    Task<DownloadedFile?> DownloadAsync(string fileName, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(string fileName, CancellationToken cancellationToken);
}