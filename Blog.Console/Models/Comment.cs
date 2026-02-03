
namespace BlogConsole.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Comment()
        {
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// Constructeur avec paramètres
        /// </summary>
        public Comment(int id, int articleId, string author, string content)
        {
            Id = id;
            ArticleId = articleId;
            Author = author;
            Content = content;
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// Affichage au format texte
        /// </summary>
        public override string ToString()
        {
            return $"[ID: {Id}] {Author}\n" +
                   $"Créé le: {CreatedAt:dd/MM/yyyy HH:mm:ss}\n" +
                   $"Commentaire: {Content}";
        }
    }
}
