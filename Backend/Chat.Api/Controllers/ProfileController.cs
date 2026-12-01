using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService=profileService;
    }

    [HttpPost("set-profile")]
    public async Task<IActionResult> SetProfile(SetProfileDto dto)
    {

        var user=User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if(!int.TryParse(user,out int userId))
            return Unauthorized();      

        var profile=await _profileService.SetProfile(userId,dto);

        return Ok(profile);
    }

    [HttpGet("view-profile")]
    public async Task<IActionResult> ViewMyProfile()
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if(!int.TryParse(user,out int userId))
            return Unauthorized();      
        
        var myProfile=await _profileService.ViewMyProfile(userId);
        return Ok(myProfile);
    }
    
    [HttpPatch("update-profile")]
    public async Task<IActionResult> UpdateMyProfile(UpdateProfileDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if(!int.TryParse(user,out int userId))
            return Unauthorized();

        var updated=await _profileService.UpdateMyProfile(userId,dto);
        return Ok(updated);

    }

}