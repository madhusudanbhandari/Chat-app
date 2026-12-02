using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class PostService:IPostService
{
    private readonly IPostRepository _repository;

    public PostService(IPostRepository postRepository)
    {
        _repository=postRepository;
    }

    public async Task<ViewPostDto> CreatePost(int userId,CreatePostDto dto)
    {
        var post=new Posts
        {
            Content=dto.Content,
            ImageUrl=dto.ImageUrl,
            UserId=userId,
        };

        await _repository.AddPost(post);
        await _repository.SaveChangesAsync();

        return new ViewPostDto
        {
            Id=post.Id,
            Content=post.Content,
            Comments=post.Comments,
            Likes=post.Likes,
            ImageUrl=post.ImageUrl,
            UserId=post.UserId
        };
    }

    public async Task<ViewPostDto?> ViewPostById(int id)
    {
        var post=await _repository.GetPostById(id);


        if (post == null)
        {
            throw new Exception("Cannot find the post");
        }

        return new ViewPostDto
        {
            Id=post.Id,
            Content=post.Content,
            Comments=post.Comments,
            Likes=post.Likes,
            ImageUrl=post.ImageUrl,
            UserId=post.UserId
        };
    } 

    public async Task<List<ViewPostDto>> ViewPostsByUserId(int userId)
    {
        var posts=await _repository.GetPostsByUserId(userId);


        return posts.Select(post=> new ViewPostDto
        {
            Id=post.Id,
            Content=post.Content,
            Comments=post.Comments,
            Likes=post.Likes,
            ImageUrl=post.ImageUrl,
            UserId=post.UserId
        }).ToList();
    } 

    public async Task LikePost(int userId,int postId)
    {
        var like=new Likes
        {
            LikedBy=userId,
            PostId=postId
        };

        await _repository.AddLike(like);
        await _repository.SaveChangesAsync();
    }

    public async Task CommentOnPost(int commentorId,int postId,AddComment dto)
    {
        var comment=new Comments
        {
            PostId=postId,
            Comment=dto.Comment,
            CommenterId=commentorId
        };

        await _repository.AddComment(comment);
        await _repository.SaveChangesAsync();


    }
}