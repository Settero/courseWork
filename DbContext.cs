using Microsoft.EntityFrameworkCore;
using CourseWork.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CourseWork.Data;

public class CourseWorkDb : IdentityDbContext<User>
{
    public CourseWorkDb(DbContextOptions<CourseWorkDb> options) : base(options) { }
    public DbSet<Post> Posts { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // обязательно для Identity

        // Связь Post → User
        modelBuilder.Entity<Post>()
            .HasOne(p => p.Author)          // навигационное свойство
            .WithMany()                     // если в User нет коллекции постов
            .HasForeignKey(p => p.AuthorId) // поле FK
            .OnDelete(DeleteBehavior.Restrict); // чтобы удаление User не удаляло пост

        // Связь Comment → User
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Author)
            .WithMany()                     // если в User нет коллекции комментариев
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Опционально: Comment → Post
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}