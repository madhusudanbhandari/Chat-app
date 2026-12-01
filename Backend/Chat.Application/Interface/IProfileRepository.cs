using Chat.Application.Dtos;
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IProfileRepository
{
    public Task AddProfile(Profile profile);
    public Task<Profile?> GetProfileById(int id);
    public Task SaveChangesAsync();
}