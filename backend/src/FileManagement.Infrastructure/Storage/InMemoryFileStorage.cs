namespace FileManagement.Infrastructure.Storage;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Domain.Entities;

public sealed class InMemoryFileStorage : IFileStorage
{
    private sealed record Entry(byte[] Content, StoredFile Metadata);

    private readonly Dictionary<string, Entry> _files = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<IReadOnlyCollection<StoredFile>> ListAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            return _files.Values.Select(entry => entry.Metadata).ToArray();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<StoredFile> UploadAsync(
        string fileName,
        Stream content,
        string contentType,
        long size,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            using var memory = new MemoryStream();
            await content.CopyToAsync(memory, cancellationToken);

            var metadata = new StoredFile(fileName, size, contentType, DateTimeOffset.UtcNow);
            _files[fileName] = new Entry(memory.ToArray(), metadata);

            return metadata;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<DownloadedFile?> DownloadAsync(string fileName, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (!_files.TryGetValue(fileName, out var entry))
            {
                return null;
            }

            var stream = new MemoryStream(entry.Content, writable: false);
            return new DownloadedFile(entry.Metadata.Name, entry.Metadata.ContentType, stream);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(string fileName, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            return _files.Remove(fileName);
        }
        finally
        {
            _gate.Release();
        }
    }
}