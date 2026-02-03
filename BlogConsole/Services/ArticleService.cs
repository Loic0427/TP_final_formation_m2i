using BlogConsole.Models;

namespace BlogConsole.Services
{
    public class ArticleService
    {
        public List<Article> _articles { get; set; }
        public int _count { get; set; }
        public CommentService _commentService { get; set; }

        public ArticleService(CommentService commentService)
        {
            _articles = new List<Article>();
            _count = 0;
            _commentService = commentService;
        }

        public Article Created(string title, string content)
        {
            Article article = new Article(_count, title, content, new List<Comment>());
            _articles.Add(article);
            _count++;
            return article;
        }

        public List<Article> GetAll()
        {
            foreach (var article in _articles)
            {
                article.Comments = _commentService.GetByArticleId(article.Id);
            }
            return _articles;
        }

        public Article GetById(int id)
        {
            Article article = _articles.FirstOrDefault(a => a.Id == id);
            if (article != null)
            {
                article.Comments = _commentService.GetByArticleId(article.Id);
            }
            return article;
        }

        public bool Update(int id, string title, string content)
        {
            Article article = _articles.FirstOrDefault(a => a.Id == id);
            if (article == null)
                return false;

            article.Title = title;
            article.Content = content;
            article.UpdatedAt = DateTime.Now;
            return true;
        }

        public bool Delete(int id)
        {
            Article article = _articles.FirstOrDefault(a => a.Id == id);
            if (article == null)
                return false;

            _commentService.DeleteByArticleId(id);

            _articles.Remove(article);
            return true;
        }

        public int Count()
        {
            return _articles.Count;
        }
    }
}
