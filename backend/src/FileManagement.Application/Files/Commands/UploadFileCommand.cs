namespace FileManagement.Application.Files.Commands;

using FileManagement.Application.Common;
using MediatR;

public sealed record UploadFileCommand(
    string Name,
    Stream Content,
    string ContentType,
    long Size) : IRequest<FileDto>;