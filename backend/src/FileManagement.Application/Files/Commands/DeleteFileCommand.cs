namespace FileManagement.Application.Files.Commands;

using MediatR;

public sealed record DeleteFileCommand(string Name) : IRequest;