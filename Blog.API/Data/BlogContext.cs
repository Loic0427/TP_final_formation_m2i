using Blog.API.Controllers;
using Blog.API.DTOs;
using BlogAPI.Models;
using BlogConsole.Services;
using Microsoft.EntityFrameworkCore;

namespace Blog.API.Data
{

    public class BlogContext : DbContext
    {
        public BlogContext(DbContextOptions<BlogContext> options) : base(options)
        {
        }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Article)
                .WithMany(a => a.Comments)
                .HasForeignKey(c => c.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Article>()
                .Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<Article>()
                .Property(a => a.Content)
                .IsRequired();

            modelBuilder.Entity<Comment>()
                .Property(c => c.Author)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Comment>()
                .Property(c => c.Content)
                .IsRequired();
        }
    }
}
