using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlogAPI.Models;
using Blog.API.Data;
using Blog.API.DTOs;


namespace BlogConsole.Services
{
    public class ArticleService
    {
        private readonly BlogContext context;

        public ArticleService(BlogContext context)
        {
            this.context = context;
        }

        public async Task<List<Article>> GetAllArticlesAsync()
        {
            return await context.Articles
                .Include(a => a.Comments)
                .ToListAsync();
        }

        public async Task<Article> GetArticleByIdAsync(int id)
        {
            var article = await context.Articles
                .Include(a => a.Comments)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null)
                throw new KeyNotFoundException($"Article avec l'ID {id} non trouvé.");

            return article;
        }

        public async Task<Article> CreateArticleAsync(CreateArticleDto dto)
        {
            var article = new Article
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            context.Articles.Add(article);
            await context.SaveChangesAsync();
            return article;
        }

        public async Task<Article> UpdateArticleAsync(int id, UpdateArticleDto dto)
        {
            var article = await GetArticleByIdAsync(id);

            article.Title = dto.Title;
            article.Content = dto.Content;
            article.UpdatedAt = DateTime.UtcNow;

            context.Articles.Update(article);
            await context.SaveChangesAsync();
            return article;
        }

        public async Task DeleteArticleAsync(int id)
        {
            var article = await GetArticleByIdAsync(id);
            context.Articles.Remove(article);
            await context.SaveChangesAsync();
        }
    }
}
