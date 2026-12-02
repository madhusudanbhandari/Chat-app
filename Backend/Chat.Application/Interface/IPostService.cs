using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IPostService
{
    public Task<ViewPostDto> CreatePost(int userId,CreatePostDto dto);

    public Task<ViewPostDto?> ViewPostById(int postId);
    public Task<List<ViewPostDto>> ViewPostsByUserId(int userId);

    public Task LikePost(int userId,int postId);
    public Task CommentOnPost(int commentorId,int postId,AddComment addComment);
}