using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Blog.API.Data;
using BlogAPI.Models;
using Blog.API.DTOs;

namespace BlogConsole.Services
{
    public class CommentService
    {
        private readonly BlogContext context;

        public CommentService(BlogContext context)
        {
            this.context = context;
        }

        public async Task<List<Comment>> GetCommentsByArticleIdAsync(int articleId)
        {
            var articleExists = await context.Articles
                .AnyAsync(a => a.Id == articleId);

            if (!articleExists)
                throw new KeyNotFoundException($"Article avec l'ID {articleId} non trouvé.");

            return await context.Comments
                .Where(c => c.ArticleId == articleId)
                .ToListAsync();
        }

        public async Task<Comment> GetCommentByIdAsync(int id)
        {
            var comment = await context.Comments
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                throw new KeyNotFoundException($"Commentaire avec l'ID {id} non trouvé.");

            return comment;
        }

        public async Task<Comment> AddCommentAsync(int articleId, CreateCommentDto dto)
        {
            var articleExists = await context.Articles
                .AnyAsync(a => a.Id == articleId);

            if (!articleExists)
                throw new KeyNotFoundException($"Article avec l'ID {articleId} non trouvé.");

            var comment = new Comment
            {
                ArticleId = articleId,
                Author = dto.Author,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            context.Comments.Add(comment);
            await context.SaveChangesAsync();
            return comment;
        }

        public async Task DeleteCommentAsync(int id)
        {
            var comment = await GetCommentByIdAsync(id);
            context.Comments.Remove(comment);
            await context.SaveChangesAsync();
        }
    }
}
