namespace FileManagement.Application.Tests.Files;

using FileManagement.Application.Abstractions;
using FileManagement.Application.Common;
using FileManagement.Application.Files.Commands;
using NSubstitute;

public sealed class DeleteFileCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenFileDoesNotExist()
    {
        var storage = Substitute.For<IFileStorage>();
        storage.DeleteAsync("missing.txt", Arg.Any<CancellationToken>()).Returns(false);

        var handler = new DeleteFileCommandHandler(storage);

        var action = async () => await handler.Handle(new DeleteFileCommand("missing.txt"), CancellationToken.None);

        await Assert.ThrowsAsync<EntityNotFoundException>(action);
    }
}