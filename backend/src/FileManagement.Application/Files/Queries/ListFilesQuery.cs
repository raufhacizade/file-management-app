namespace FileManagement.Application.Files.Queries;

using FileManagement.Application.Common;
using MediatR;

public sealed record ListFilesQuery : IRequest<IReadOnlyCollection<FileDto>>;