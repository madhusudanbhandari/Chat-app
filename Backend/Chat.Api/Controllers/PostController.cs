using System.Security.Claims;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService=postService;
    }
    

    [HttpPost("add-post")]
    public async Task<IActionResult> AddPost([FromForm]CreatePostDto dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
                return Unauthorized();
        }


        var post=await _postService.CreatePost(userId,dto);

        return Ok(post);
    }

    [HttpPost("get-post-byId")]
    public async Task<IActionResult> GetPostById(int id)
    {
        var post=await _postService.ViewPostById(id);

        return Ok(post);
    }

    [HttpGet("get-post-byUserId")]
    public async Task<IActionResult> GetPostByUserId(int userId)
    {

       
        var posts=await _postService.ViewPostsByUserId(userId);

        return Ok(posts);
    }

    [HttpPost("like-post")]
    public async Task<IActionResult> LikePost(int postId)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int userId))
        {
                return Unauthorized();
        }

        await _postService.LikePost(userId,postId);

        return Ok();

    }

    [HttpPost("comment")]
    public async Task<IActionResult> Comment(int postId,AddComment dto)
    {
        var user=User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(user,out int commentorId))
        {
                return Unauthorized();
        }


        await _postService.CommentOnPost(commentorId,postId,dto);

        return Ok();


    }

    [HttpGet("view-all-posts")]
    public async Task<IActionResult> ViewAllPosts()
    {
        var posts=await _postService.ViewAllPosts();
        return Ok(posts);
    }

    

}