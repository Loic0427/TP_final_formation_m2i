using Blog.API.DTOs;
using BlogAPI.Models;
using BlogConsole.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/v1/articles")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly ArticleService articleService;
        private readonly CommentService commentService;

        public ArticlesController(ArticleService articleService, CommentService commentService)
        {
            this.articleService = articleService;
            this.commentService = commentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticles()
        {

            try
            {
                var articles = await articleService.GetAllArticlesAsync();
                return Ok(articles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Article>> GetArticle(int id)
        {
            try
            {
                var article = await articleService.GetArticleByIdAsync(id);
                return Ok(article);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Article>> CreateArticle(CreateArticleDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Title))
                    return BadRequest(new { message = "Le titre est requis." });

                if (string.IsNullOrWhiteSpace(dto.Content))
                    return BadRequest(new { message = "Le contenu est requis." });

                var article = await articleService.CreateArticleAsync(dto);
                return CreatedAtAction(nameof(GetArticle), new { id = article.Id }, article);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Article>> UpdateArticle(int id, UpdateArticleDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Title))
                    return BadRequest(new { message = "Le titre est requis." });

                if (string.IsNullOrWhiteSpace(dto.Content))
                    return BadRequest(new { message = "Le contenu est requis." });

                var article = await articleService.UpdateArticleAsync(id, dto);
                return Ok(article);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            try
            {
                await articleService.DeleteArticleAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        [HttpGet("{id}/comments")]
        public async Task<ActionResult<IEnumerable<Comment>>> GetArticleComments(int id)
        {
            try
            {
                var comments = await commentService.GetCommentsByArticleIdAsync(id);
                return Ok(comments);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }


        [HttpPost("{id}/comments")]
        public async Task<ActionResult<Comment>> AddCommentToArticle(int id, CreateCommentDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Author))
                    return BadRequest(new { message = "L'auteur est requis." });

                if (string.IsNullOrWhiteSpace(dto.Content))
                    return BadRequest(new { message = "Le contenu du commentaire est requis." });

                var comment = await commentService.AddCommentAsync(id, dto);
                return CreatedAtAction(nameof(CommentsController.GetComment),
                    new { controller = "Comments", id = comment.Id }, comment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }
    }
}
