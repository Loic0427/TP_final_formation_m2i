namespace BlogConsole.Models
{
    public class Article
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<Comment> Comments { get; set; }


        public Article() 
        {
            Comments = new List<Comment>();
            CreatedAt = DateTime.Now;
        }

        public Article(string title, string content, List<Comment> comments)
        {
            Title = title;
            Content = content;
            Comments = comments ?? new List<Comment>();
            CreatedAt = DateTime.Now;
        }

        public Article(int id, string title, string content, List<Comment> comments) : this(title, content, comments)
        {
            Id = id;
        }


        public override string ToString()
        {
            string commentsList;
            if (Comments == null || Comments.Count == 0)
            {
                commentsList = "Aucun commentaire";
            }
            else
            {
                commentsList = string.Join("\n  ", Comments.Select(c => c.ToString()));
            }

            return $"|==================================|\n|ID : {Id}\n|Title : {Title}\n|Content : {Content}\n|CretedAt : {CreatedAt}\n|UpdatedAt : {UpdatedAt}\n|Comments : ({Comments?.Count ?? 0})\n {commentsList}\n|==================================|\n"; 
        }
    }
}
