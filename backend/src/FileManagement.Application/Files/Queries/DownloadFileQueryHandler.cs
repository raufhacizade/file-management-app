namespace FileManagement.Application.Files.Queries;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Domain.Entities;
using FileManagement.Domain.Exceptions;
using MediatR;

public sealed class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, DownloadedFile>
{
    private readonly IFileStorage _fileStorage;

    public DownloadFileQueryHandler(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
    }

    public async Task<DownloadedFile> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var normalizedName = StoredFile.NormalizeFileName(request.Name);
            var downloaded = await _fileStorage.DownloadAsync(normalizedName, cancellationToken);

            if (downloaded is null)
            {
                throw new EntityNotFoundException($"File '{normalizedName}' was not found.");
            }

            return downloaded;
        }
        catch (DomainValidationException ex)
        {
            throw new ApplicationValidationException(ex.Message);
        }
    }
}