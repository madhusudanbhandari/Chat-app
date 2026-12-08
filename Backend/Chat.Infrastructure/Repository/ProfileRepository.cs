using System.Security.Cryptography.X509Certificates;
using Chat.Application.Dtos;
using Chat.Application.Interface;
using Chat.Domain.Entities;
using Chat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Repository;

public class ProfileRepository:IProfileRepository
{
    private readonly ChatDbContext _context;

    public ProfileRepository(ChatDbContext context)
    {
        _context=context;
    }
    public async Task AddProfile(UserProfile profile)
    {
        await _context.Profiles.AddAsync(profile);
        
    }

    public async Task<UserProfile?> GetProfileById(int id)
    {
    return  await _context.Profiles.FirstOrDefaultAsync(p=>p.UserId==id);

    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}