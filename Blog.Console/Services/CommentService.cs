using BlogConsole.Models;

namespace BlogConsole.Services
{
    public class CommentService
    {
        private int nextCommentId = 1;
        private ArticleService articleService;

        public CommentService(ArticleService articleService)
        {
            this.articleService = articleService;
        }

        /// <summary>
        /// Ajoute un commentaire à un article
        /// </summary>
        public Comment AddComment(int articleId, string author, string content)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("L'auteur ne peut pas être vide.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Le contenu du commentaire ne peut pas être vide.");

            var article = articleService.GetArticleById(articleId);
            var comment = new Comment(nextCommentId++, articleId, author, content);
            article.Comments.Add(comment);
            return comment;
        }

        /// <summary>
        /// Récupère tous les commentaires d'un article
        /// </summary>
        public List<Comment> GetCommentsByArticleId(int articleId)
        {
            var article = articleService.GetArticleById(articleId);
            return article.Comments;
        }

        /// <summary>
        /// Récupère un commentaire par son ID
        /// </summary>
        public Comment GetCommentById(int commentId)
        {
            var allArticles = articleService.GetAllArticles();
            foreach (var article in allArticles)
            {
                var comment = article.Comments.FirstOrDefault(c => c.Id == commentId);
                if (comment != null)
                    return comment;
            }
            throw new InvalidOperationException($"Commentaire avec l'ID {commentId} non trouvé.");
        }

        /// <summary>
        /// Supprime un commentaire
        /// </summary>
        public void DeleteComment(int commentId)
        {
            var comment = GetCommentById(commentId);
            var article = articleService.GetArticleById(comment.ArticleId);
            article.Comments.Remove(comment);
        }
    }
}
