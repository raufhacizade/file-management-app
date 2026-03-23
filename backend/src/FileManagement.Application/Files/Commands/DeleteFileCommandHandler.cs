namespace FileManagement.Application.Files.Commands;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Domain.Entities;
using FileManagement.Domain.Exceptions;
using MediatR;

public sealed class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand>
{
    private readonly IFileStorage _fileStorage;

    public DeleteFileCommandHandler(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
    }

    public async Task<Unit> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var normalizedName = StoredFile.NormalizeFileName(request.Name);
            var deleted = await _fileStorage.DeleteAsync(normalizedName, cancellationToken);

            if (!deleted)
            {
                throw new EntityNotFoundException($"File '{normalizedName}' was not found.");
            }
        }
        catch (DomainValidationException ex)
        {
            throw new ApplicationValidationException(ex.Message);
        }

        return Unit.Value;
    }
}