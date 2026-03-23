namespace FileManagement.Application.Tests.Files;

using System.Text;
using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Application.Files.Commands;
using FileManagement.Domain.Entities;
using NSubstitute;

public sealed class UploadFileCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldUploadAndReturnDto_WhenInputIsValid()
    {
        var storage = Substitute.For<IFileStorage>();
        var handler = new UploadFileCommandHandler(storage);
        var content = new MemoryStream(Encoding.UTF8.GetBytes("hello"));

        storage.UploadAsync("my.txt", Arg.Any<Stream>(), "text/plain", 5, Arg.Any<CancellationToken>())
            .Returns(new StoredFile("my.txt", 5, "text/plain", DateTimeOffset.UtcNow));

        var command = new UploadFileCommand("my.txt", content, "text/plain", 5);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("my.txt", result.Name);

        await storage.Received(1)
            .UploadAsync("my.txt", Arg.Any<Stream>(), "text/plain", 5, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ShouldThrowValidation_WhenFileIsEmpty()
    {
        var storage = Substitute.For<IFileStorage>();
        var handler = new UploadFileCommandHandler(storage);
        var command = new UploadFileCommand("empty.txt", Stream.Null, "text/plain", 0);

        var action = async () => await handler.Handle(command, CancellationToken.None);

        await Assert.ThrowsAsync<ApplicationValidationException>(action);
    }

    [Fact]
    public async Task Handle_ShouldThrowValidation_WhenExtensionIsNotAllowed()
    {
        var storage = Substitute.For<IFileStorage>();
        var handler = new UploadFileCommandHandler(storage);
        var content = new MemoryStream(Encoding.UTF8.GetBytes("hello"));
        var command = new UploadFileCommand("virus.exe", content, "application/octet-stream", 5);

        var action = async () => await handler.Handle(command, CancellationToken.None);

        var ex = await Assert.ThrowsAsync<ApplicationValidationException>(action);
        Assert.Equal("Unsupported file type. Allowed extensions: .pdf, .jpeg, .txt.", ex.Message);
    }

    [Fact]
    public async Task Handle_ShouldAllowPdfExtension_WhenInputIsValid()
    {
        var storage = Substitute.For<IFileStorage>();
        var handler = new UploadFileCommandHandler(storage);
        var content = new MemoryStream(Encoding.UTF8.GetBytes("pdf-content"));

        storage.UploadAsync("doc.PDF", Arg.Any<Stream>(), "application/pdf", 11, Arg.Any<CancellationToken>())
            .Returns(new StoredFile("doc.PDF", 11, "application/pdf", DateTimeOffset.UtcNow));

        var command = new UploadFileCommand("doc.PDF", content, "application/pdf", 11);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("doc.PDF", result.Name);

        await storage.Received(1)
            .UploadAsync("doc.PDF", Arg.Any<Stream>(), "application/pdf", 11, Arg.Any<CancellationToken>());
    }
}