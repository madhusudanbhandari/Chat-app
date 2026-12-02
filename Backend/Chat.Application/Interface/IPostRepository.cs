using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IPostRepository
{
    public Task AddPost(Posts posts);
    public Task<Posts?> GetPostById(int id);
    public Task<List<Posts>> GetPostsByUserId(int userId);

    public Task<List<Posts>> GetAllPosts();
    public Task AddLike(Likes like);
    public Task AddComment(Comments comments);

    public Task SaveChangesAsync();

}