using System.Formats.Asn1;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;

namespace Chat.Application.Service;

public class PostService:IPostService
{
    private readonly IPostRepository _repository;
    private readonly IImageStorageService _imageStorage;
    private readonly INotificationRepository _notificationRepository;

    public PostService(IPostRepository postRepository,IImageStorageService imageStorage,INotificationRepository notificationRepository)
    {
        _repository=postRepository;
        _imageStorage=imageStorage;
        _notificationRepository=notificationRepository;
    }

    public async Task<ViewPostDto> CreatePost(int userId,CreatePostDto dto)
    {
        var imageUrl=string.Empty;

        if (dto.ImageUrl != null)
        {
            if (dto.ImageUrl.Length > 5 * 1024 * 1024)
            {
                throw new ArgumentException(
                    "Image size cannot exceed 5 MB."
                );
            }

            var allowedTypes = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp",
                "image/gif"
            };

            if (!allowedTypes.Contains(dto.ImageUrl.ContentType))
            {
                throw new ArgumentException(
                    "Only JPEG, PNG, WEBP and GIF images are allowed."
                );
            }

            using var stream = dto.ImageUrl.OpenReadStream();


            imageUrl = await _imageStorage.UploadImageAsync(
                stream,
                dto.ImageUrl.FileName
            );
        }


        var post=new Posts
        {
            Content=dto.Content,
            ImageUrl=imageUrl,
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
            UserName=post.user?.Name??"Unknown",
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
            UserName=post.user?.Name??"Unknown",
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
            UserName = post.user?.Name??"Unknown",
            ImageUrl=post.ImageUrl,
            UserId=post.UserId
        }).ToList();
    } 

    public async Task LikePost(int userId,int postId)
    {

        var post=await _repository.GetPostById(postId);

        var like=new Likes
        {
            LikedBy=userId,
            PostId=postId
        };

        await _repository.AddLike(like);
        await _repository.SaveChangesAsync();

        if (post == null)
        {
            throw new Exception("Cannot find the post");
        }

        if(post.UserId==userId)
            return;

        var notification= new Notifications
        {
            Title="New Like",
            Description=$"{userId} liked your post",
            At=DateTime.UtcNow,
            SenderId=userId,
            ReceiverId=post.UserId
        };

        await _notificationRepository.AddNotification(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    public async Task CommentOnPost(int commentorId,int postId,AddComment dto)
    {
        var post=await _repository.GetPostById(postId);

        var comment=new Comments
        {
            PostId=postId,
            Comment=dto.Comment,
            CommenterId=commentorId
        };

        await _repository.AddComment(comment);
        await _repository.SaveChangesAsync();


        if (post == null)
        {
            throw new Exception("Cannot find the post");
        }

        var notification= new Notifications
        {
            Title="New Comment",
            Description=$"{commentorId} Commented on your post",
            At=DateTime.UtcNow,
            SenderId=commentorId,
            ReceiverId=post.UserId
        };

        await _notificationRepository.AddNotification(notification);
        await _notificationRepository.SaveChangesAsync();


    }

    public async Task<List<ViewPostDto>> ViewAllPosts()
    {
        var posts=await _repository.GetAllPosts();

        return posts.Select(post=> new ViewPostDto
        {
            Id=post.Id,
            Content=post.Content,
            Comments=post.Comments,
            Likes=post.Likes,
            ImageUrl=post.ImageUrl,
            UserId=post.UserId,
            UserName=post.user?.Name??"unknonw"
        }).ToList();
    }
}