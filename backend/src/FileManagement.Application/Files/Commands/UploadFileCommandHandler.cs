namespace FileManagement.Application.Files.Commands;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Domain.Entities;
using FileManagement.Domain.Exceptions;
using MediatR;

public sealed class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, FileDto>
{
    public const long MaxAllowedBytes = 25 * 1024 * 1024;

    private readonly IFileStorage _fileStorage;

    public UploadFileCommandHandler(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
    }

    public async Task<FileDto> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        if (request.Content is null)
        {
            throw new ApplicationValidationException("File content is required.");
        }

        if (request.Size <= 0)
        {
            throw new ApplicationValidationException("File cannot be empty.");
        }

        if (request.Size > MaxAllowedBytes)
        {
            throw new ApplicationValidationException($"File exceeds the maximum size of {MaxAllowedBytes} bytes.");
        }

        FileExtensionValidation.EnsureAllowed(request.Name);

        try
        {
            var normalizedName = StoredFile.NormalizeFileName(request.Name);
            var contentType = string.IsNullOrWhiteSpace(request.ContentType)
                ? "application/octet-stream"
                : request.ContentType.Trim();

            var uploaded = await _fileStorage.UploadAsync(
                normalizedName,
                request.Content,
                contentType,
                request.Size,
                cancellationToken);

            return uploaded.ToDto();
        }
        catch (DomainValidationException ex)
        {
            throw new ApplicationValidationException(ex.Message);
        }
    }
}