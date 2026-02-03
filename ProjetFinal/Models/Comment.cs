namespace ProjetFinal.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; } // foreign key
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
