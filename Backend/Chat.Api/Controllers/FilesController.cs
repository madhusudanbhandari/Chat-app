using System.Security.Claims;
using Chat.Application.Dtos;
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

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedAccessException();

        return id;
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

        var ownerId = GetCurrentUserId();

        await using var stream = file.OpenReadStream();

        var result = await _fileService.UploadFileAsync(
            ownerId,
            folderId,
            file.FileName,
            stream,
            file.Length,
            file.ContentType,
            cancellationToken);

        return Ok(result);
    }

    // [HttpGet]
    // public async Task<ActionResult<List<FileDto>>> GetAllFiles()
    // {
    //     var ownerId = GetCurrentUserId();

    //     var files = await _fileService.GetAllFilesAsync(ownerId);

    //     return Ok(files);
    // }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FileDto>> GetFile(int id)
    {
        var ownerId = GetCurrentUserId();

        var file = await _fileService.GetFileByIdAsync(
            id, ownerId);

        if (file == null)
            return NotFound("File not found.");

        return Ok(file);
    }

    [HttpGet("folder/{folderId:int}")]
    public async Task<ActionResult<List<FileDto>>> GetFilesByFolder(
        int folderId)
    {
        var ownerId = GetCurrentUserId();

        var files = await _fileService.GetFilesByFolderAsync(
            folderId, ownerId);

        return Ok(files);
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(
        int id,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        var file = await _fileService.GetFileByIdAsync(
            id, ownerId);

        if (file == null)
            return NotFound("File not found.");

        Response.ContentType = file.ContentType;
        Response.Headers.ContentDisposition =
            $"attachment; filename*=UTF-8''{Uri.EscapeDataString(file.FileName)}";

        Response.ContentLength = file.Size;

        await _fileService.DownloadFileAsync(
            id,
            ownerId,
            Response.Body,
            cancellationToken);

        return new EmptyResult();
    }

    [HttpPut("{id:int}/rename")]
    public async Task<IActionResult> Rename(
        int id,
        [FromBody] RenameFileDto dto)
    {
        var ownerId = GetCurrentUserId();

        await _fileService.RenameFileAsync(
            id, ownerId, dto.FileName);

        return NoContent();
    }

    [HttpPut("{id:int}/move")]
    public async Task<IActionResult> Move(
        int id,
        [FromBody] MoveFileDto dto)
    {
        var ownerId = GetCurrentUserId();

        await _fileService.MoveFileAsync(
            id, ownerId, dto.FolderId);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();

        await _fileService.DeleteFileAsync(
            id, ownerId, cancellationToken);

        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<FileDto>>> GetPagedFiles([FromQuery]FileQueryDto query)
    {
        var ownerId = GetCurrentUserId();

        var result = await _fileService.GetPagedFilesAsync(
            ownerId,
            query);

        return Ok(result);
    }
}