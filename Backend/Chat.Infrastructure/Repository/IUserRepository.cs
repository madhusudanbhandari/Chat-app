using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class UserRepository : IUserRepository
{
    private readonly ChatDbContext _context;

    public UserRepository(ChatDbContext context)
    {
        _context=context;
    }
    public async Task AddUser(User user)
    {
        
         await _context.Users.AddAsync(user);
    }

    public async Task<User?> GetUserById(int id)
    {
        var user=await _context.Users.FirstOrDefaultAsync(u=>u.Id==id);
        
        if(user==null)
            return null;

        return user;

    }

    public async Task<User?> GetUserByEmail(string email)
    {
        var user=await _context.Users.FirstOrDefaultAsync(u=>u.Email==email);
        
        if(user==null)
            return null;

        return user;

    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}