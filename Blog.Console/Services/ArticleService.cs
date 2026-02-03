using BlogConsole.Models;

namespace BlogConsole.Services
{
    public class ArticleService
    {
        private List<Article> articles = new List<Article>();
        private int nextArticleId = 1;

        /// <summary>
        /// Crée un nouvel article
        /// </summary>
        public Article CreateArticle(string title, string content)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Le titre ne peut pas être vide.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Le contenu ne peut pas être vide.");

            var article = new Article(nextArticleId++, title, content);
            articles.Add(article);
            return article;
        }

        /// <summary>
        /// Récupère tous les articles
        /// </summary>
        public List<Article> GetAllArticles()
        {
            return articles;
        }

        /// <summary>
        /// Récupère un article par son ID
        /// </summary>
        public Article GetArticleById(int id)
        {
            var article = articles.FirstOrDefault(a => a.Id == id);
            if (article == null)
                throw new InvalidOperationException($"Article avec l'ID {id} non trouvé.");
            return article;
        }

        /// <summary>
        /// Modifie un article existant
        /// </summary>
        public Article UpdateArticle(int id, string title, string content)
        {
            var article = GetArticleById(id);

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Le titre ne peut pas être vide.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Le contenu ne peut pas être vide.");

            article.Title = title;
            article.Content = content;
            article.UpdatedAt = DateTime.Now;
            return article;
        }

        /// <summary>
        /// Supprime un article
        /// </summary>
        public void DeleteArticle(int id)
        {
            var article = GetArticleById(id);
            articles.Remove(article);
        }
    }
}
