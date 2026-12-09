using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FolderController : ControllerBase
{
    private readonly IFolderService _folderService;
    
    public FolderController(IFolderService folderService)
    {
        _folderService=folderService;
    }

    [HttpPost("add-folder")]
    public async Task<IActionResult> AddProfile(AddFolderDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
            return Unauthorized();


        var folder=await _folderService.AddFolder(userId,dto);

        return Ok(folder);

    }

    [HttpGet("view-folder")]
    public async Task<IActionResult> ViewFolder(int id)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
            return Unauthorized();

        var folder=await _folderService.ViewFolder(id,userId);

        return Ok(folder);
    }

    [HttpGet("view-all-folders")]
    public async Task<IActionResult> ViewAllFolders()
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
            return Unauthorized();

        var folders=await _folderService.ViewAllFolders(userId);

        return Ok(folders);
    }

    [HttpPut("update-folder")]
    public async Task<IActionResult> UpdateFolder(int folderId,UpdateFolderDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
            return Unauthorized();
        
        var folder=await _folderService.UpdateFolder(userId,folderId,dto);

        return Ok(folder);
    }

    [HttpDelete("delete-folder")]
    public async Task<IActionResult> DeleteFolder(int folderId)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
            return Unauthorized();


        await _folderService.DeleteFolder(userId,folderId);

        return Ok();
    }

}