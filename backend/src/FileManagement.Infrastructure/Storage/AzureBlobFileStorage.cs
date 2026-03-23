namespace FileManagement.Infrastructure.Storage;

using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Domain.Entities;

public sealed class AzureBlobFileStorage : IFileStorage
{
    private readonly BlobContainerClient _containerClient;

    public AzureBlobFileStorage(BlobContainerClient containerClient)
    {
        _containerClient = containerClient;
    }

    public async Task<IReadOnlyCollection<StoredFile>> ListAsync(CancellationToken cancellationToken)
    {
        await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var files = new List<StoredFile>();

        await foreach (var blob in _containerClient.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            var uploadedAt = blob.Properties.LastModified ?? DateTimeOffset.UtcNow;
            var contentType = string.IsNullOrWhiteSpace(blob.Properties.ContentType)
                ? "application/octet-stream"
                : blob.Properties.ContentType;

            files.Add(new StoredFile(blob.Name, blob.Properties.ContentLength ?? 0, contentType, uploadedAt));
        }

        return files;
    }

    public async Task<StoredFile> UploadAsync(
        string fileName,
        Stream content,
        string contentType,
        long size,
        CancellationToken cancellationToken)
    {
        await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var blobClient = _containerClient.GetBlobClient(fileName);
        await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = contentType
            }
        };

        await blobClient.UploadAsync(content, uploadOptions, cancellationToken);

        return new StoredFile(fileName, size, contentType, DateTimeOffset.UtcNow);
    }

    public async Task<DownloadedFile?> DownloadAsync(string fileName, CancellationToken cancellationToken)
    {
        await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var blobClient = _containerClient.GetBlobClient(fileName);

        if (!await blobClient.ExistsAsync(cancellationToken))
        {
            return null;
        }

        Response<BlobDownloadStreamingResult> response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
        var contentType = string.IsNullOrWhiteSpace(response.Value.Details.ContentType)
            ? "application/octet-stream"
            : response.Value.Details.ContentType;

        return new DownloadedFile(fileName, contentType, response.Value.Content);
    }

    public async Task<bool> DeleteAsync(string fileName, CancellationToken cancellationToken)
    {
        await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var blobClient = _containerClient.GetBlobClient(fileName);
        var result = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);

        return result.Value;
    }
}