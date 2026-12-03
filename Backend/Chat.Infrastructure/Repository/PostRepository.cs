using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class PostRepository:IPostRepository
{
    private readonly ChatDbContext _context;

    public PostRepository(ChatDbContext context)
    {
        _context=context;
    }

    public async Task AddPost(Posts posts)
    {
        await _context.Posts.AddAsync(posts);
    }

    public async Task<Posts?> GetPostById(int id)
    {
        var post=await _context.Posts
                        .Include(p=>p.Likes)
                        .Include(p=>p.Comments)
                        .Include(p=>p.user)
                        .FirstOrDefaultAsync(p=>p.Id==id);

        if(post==null)
            throw new Exception("Cannot find the post");

        return post;
    }

    public async Task<List<Posts>> GetPostsByUserId(int userId)
    {
        var posts=await _context.Posts.Where(p=>p.UserId==userId)
                                .Include(p=>p.Likes)
                                .Include(p=>p.Comments)
                                .Include(p=>p.user)
                                .AsNoTracking()
                                .ToListAsync();
        return posts;
    }

    public async Task<List<Posts>> GetAllPosts()
    {
        return await _context.Posts
                            .Include(p=>p.Likes)
                            .Include(p=>p.user)
                            .Include(p=>p.Comments)
                            .ToListAsync();
    } 

    public async Task AddLike(Likes likes)
    {
        await _context.Likes.AddAsync(likes);
    }

    public async Task AddComment(Comments comments)
    {
        await _context.Comments.AddAsync(comments);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}