
using System.Security.Claims;
using Chat.Application.DTOs;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;

    public FilesController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<FileDto>> Upload(
        IFormFile file,
        [FromForm] int? folderId,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please select a file.");

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var ownerId))
            return Unauthorized();

        await using var stream = file.OpenReadStream();

        var result = await _fileService.UploadFileAsync(
            ownerId,
            folderId,
            file.FileName,
            stream,
            file.Length,
            file.ContentType,
            cancellationToken
        );

        return CreatedAtAction(
            nameof(Upload),
            new { id = result.Id },
            result
        );
    }
}
