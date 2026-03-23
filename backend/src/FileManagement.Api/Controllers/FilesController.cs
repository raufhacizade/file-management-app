namespace FileManagement.Api.Controllers;

using FileManagement.Application.Common;
using FileManagement.Application.Files.Commands;
using FileManagement.Application.Files.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public FilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<FileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<FileDto>>> List(CancellationToken cancellationToken)
    {
        var files = await _mediator.Send(new ListFilesQuery(), cancellationToken);
        return Ok(files);
    }

    [HttpPost]
    [ProducesResponseType(typeof(FileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FileDto>> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            throw new ApplicationValidationException("File payload is required.");
        }

        FileExtensionValidation.EnsureAllowed(file.FileName);

        await using var stream = file.OpenReadStream();

        var uploaded = await _mediator.Send(
            new UploadFileCommand(file.FileName, stream, file.ContentType ?? string.Empty, file.Length),
            cancellationToken);

        return CreatedAtAction(nameof(Download), new { name = uploaded.Name }, uploaded);
    }

    [HttpGet("{name}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(string name, CancellationToken cancellationToken)
    {
        var file = await _mediator.Send(new DownloadFileQuery(name), cancellationToken);
        return File(file.Content, file.ContentType, file.Name);
    }

    [HttpDelete("{name}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string name, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteFileCommand(name), cancellationToken);
        return NoContent();
    }
}