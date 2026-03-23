namespace FileManagement.Application.Files.Queries;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using MediatR;

public sealed class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, IReadOnlyCollection<FileDto>>
{
    private readonly IFileStorage _fileStorage;

    public ListFilesQueryHandler(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
    }

    public async Task<IReadOnlyCollection<FileDto>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
    {
        var files = await _fileStorage.ListAsync(cancellationToken);

        return files
            .OrderByDescending(file => file.UploadedAt)
            .Select(file => file.ToDto())
            .ToArray();
    }
}