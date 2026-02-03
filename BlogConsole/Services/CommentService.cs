using BlogConsole.Models;

namespace BlogConsole.Services
{
    public class CommentService
    {
        private List<Comment> _comments;
        private int _count;

        public CommentService()
        {
            _comments = new List<Comment>();
            _count = 0;
        }

        public Comment Created(int articleId, string author, string content)
        {
            Comment comment = new Comment(_count,articleId,author,content);
            _comments.Add(comment);
            _count++;
            return comment;
        }

        public List<Comment> GetAll()
        {
            return _comments;
        }

        public Comment GetById (int id)
        {
            return _comments.FirstOrDefault(c => c.Id == id);
        }

        public List<Comment> GetByArticleId(int articleId)
        {
            return _comments.Where(c => c.ArticleId == articleId).ToList();
        }

        public bool Update(int id, string author, string content)
        {
            Comment comment = GetById(id);
            if (comment == null)
                return false;

            comment.Author = author;
            comment.Content = content;
            return true;
        }

        public bool Delete(int id)
        {
            Comment comment = GetById(id);
            if (comment == null)
                return false;

            _comments.Remove(comment);
            return true;
        }

        public int DeleteByArticleId(int articleId)
        {
            List<Comment> commentsToDelete = GetByArticleId(articleId);
            foreach (var comment in commentsToDelete)
            {
                _comments.Remove(comment);
            }
            return commentsToDelete.Count;
        }

    }
}
