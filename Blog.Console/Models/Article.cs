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

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Article()
        {
            Comments = new List<Comment>();
            CreatedAt = DateTime.Now;
            UpdatedAt = null;
        }

        /// <summary>
        /// Constructeur avec paramètres
        /// </summary>
        public Article(int id, string title, string content)
        {
            Id = id;
            Title = title;
            Content = content;
            CreatedAt = DateTime.Now;
            UpdatedAt = null;
            Comments = new List<Comment>();
        }

        /// <summary>
        /// Affichage au format texte
        /// </summary>
        public override string ToString()
        {
            return $"[ID: {Id}] {Title}\n" +
                   $"Créé le: {CreatedAt:dd/MM/yyyy HH:mm:ss}\n" +
                   (UpdatedAt.HasValue ? $"Modifié le: {UpdatedAt:dd/MM/yyyy HH:mm:ss}\n" : "") +
                   $"Contenu: {Content}\n" +
                   $"Nombre de commentaires: {Comments.Count}";
        }
    }
}
