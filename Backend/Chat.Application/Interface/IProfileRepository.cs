using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IProfileRepository
{
    public Task AddProfile(UserProfile profile);
    public Task<UserProfile?> GetProfileById(int id);
    public Task SaveChangesAsync();
}