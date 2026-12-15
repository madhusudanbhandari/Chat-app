using Microsoft.EntityFrameworkCore;
using Chat.Domain.Entities;

namespace Chat.Infrastructure.Data;

public class ChatDbContext : DbContext
{
    public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users=>Set<User>();
    public DbSet<UserProfile> Profiles=>Set<UserProfile>();
    public DbSet<Message> Messages=>Set<Message>();
    public DbSet<Posts> Posts=>Set<Posts>();
    public DbSet<Likes> Likes=>Set<Likes>();
    public DbSet<Comments> Comments=>Set<Comments>();
    public DbSet<Files> Files=>Set<Files>();
    public DbSet<Folder> Folders=>Set<Folder>();
    public DbSet<Notifications> Notifications=>Set<Notifications>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasKey(u=>u.Id);

        modelBuilder.Entity<User>()
            .HasOne(u=>u.Profile)
            .WithOne(p=>p.User)
            .HasForeignKey<UserProfile>(p=>p.UserId)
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

        modelBuilder.Entity<Likes>()
            .HasOne(l=>l.posts)
            .WithMany(p=>p.Likes)
            .HasForeignKey(l=>l.PostId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Comments>()
            .HasOne(c=>c.Posts)
            .WithMany(p=>p.Comments)
            .HasForeignKey(c=>c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Likes>()
            .HasOne(l=>l.User)
            .WithMany()
            .HasForeignKey(l=>l.LikedBy)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Files>()
            .HasOne(f=>f.Folder)
            .WithMany(fo=>fo.Files)
            .HasForeignKey(f=>f.FolderId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notifications>()
            .HasOne(n=>n.Receiver)
            .WithMany()
            .HasForeignKey(n=>n.ReceiverId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notifications>()
            .HasOne(n=>n.Sender)
            .WithMany()
            .HasForeignKey(n=>n.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
            
           
       


    }

}