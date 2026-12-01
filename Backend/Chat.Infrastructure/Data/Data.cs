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
    public DbSet<Message> Messages=>Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasKey(u=>u.Id);

        modelBuilder.Entity<User>()
            .HasOne(u=>u.Profile)
            .WithOne(p=>p.User)
            .HasForeignKey<Profile>(p=>p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Message>()
            .HasOne(m=>m.Sender)
            .WithMany(s=>s.SentMessages)
            .HasForeignKey(m=>m.SenderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Message>()
            .HasOne(m=>m.Receiver)
            .WithMany(r=>r.ReceivedMessages)
            .HasForeignKey(m=>m.ReceiverId)
            .OnDelete(DeleteBehavior.Cascade);

            
       


    }

}