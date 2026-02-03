using Microsoft.AspNetCore.Http.HttpResults;

namespace BlogConsole.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; } // foreign key
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }


        public Comment()
        {
            CreatedAt = DateTime.Now;
        }

        public Comment(string author, string content)
        {
            Author = author;
            Content = content;
            CreatedAt = DateTime.Now;
        }

        public Comment(int id, int articleId, string author, string content) : this(author,content)
        {
            Id = id;
            ArticleId = articleId;
            CreatedAt = DateTime.Now;
        }


        public override string ToString()
        {
            return $"  |Author : {Author}\n   |Content : {Content}\n   |CreatedAt : {CreatedAt}";
        }
    }
}
