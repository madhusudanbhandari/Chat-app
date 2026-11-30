
using Chat.Domain.Entities;

namespace Chat.Application.Interface;

public interface IUserRepository
{
    public Task AddUser(User user);
    public Task<User?> GetUserById(int id);
    public Task<User?> GetUserByEmail(string email);

    public Task SaveChangesAsync();
}