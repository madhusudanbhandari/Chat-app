using Microsoft.EntityFrameworkCore;
using Chat.Domain.Entities;

namespace Chat.Infrastructure.Data;

public class ChatDbContext : DbContext
{
    public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users=>Set<User>();
    public DbSet<Profile> Profiles=>Set<Profile>();
    public DbSet<Message> Chats=>Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasKey(u=>u.Id);

        modelBuilder.Entity<User>()
            .HasOne(u=>u.Profile)
            .WithOne(p=>p.User)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<User>()
            .HasMany(u=>u.Messages);


    }

}