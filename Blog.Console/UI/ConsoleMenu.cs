using BlogConsole.Models;
using BlogConsole.Services;
namespace BlogConsole.UI
{
    public class ConsoleMenu
    {
        private ArticleService articleService;
        private CommentService commentService;

        public ConsoleMenu(ArticleService articleService, CommentService commentService)
        {
            this.articleService = articleService;
            this.commentService = commentService;
        }
        

        public void Start()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                ConsoleHelper.DisplayTitle("=== MENU ===");

                Console.WriteLine("1. Lister les articles");
                Console.WriteLine("2. Créer un article");
                Console.WriteLine("3. Voir un article");
                Console.WriteLine("4. Modifier un article");
                Console.WriteLine("5. Supprimer un article");
                Console.WriteLine("6. Ajouter un commentaire");
                Console.WriteLine("7. Supprimer un commentaire");
                Console.WriteLine("0. Quitter");
                Console.WriteLine();

                string choice = ConsoleHelper.ReadInput("Votre choix : ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ListArticles();
                            break;
                        case "2":
                            CreateArticle();
                            break;
                        case "3":
                            ViewArticle();
                            break;
                        case "4":
                            UpdateArticle();
                            break;
                        case "5":
                            DeleteArticle();
                            break;
                        case "6":
                            AddComment();
                            break;
                        case "7":
                            DeleteComment();
                            break;
                        case "0":
                            running = false;
                            ConsoleHelper.DisplayInfo("Au revoir !");
                            break;
                        default:
                            ConsoleHelper.DisplayError("Choix invalide. Veuillez réessayer.");
                            ConsoleHelper.PressAnyKeyToContinue();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.DisplayError(ex.Message);
                    ConsoleHelper.PressAnyKeyToContinue();
                }
            }
        }

        private void ListArticles()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("LISTE DES ARTICLES");

            var articles = articleService.GetAllArticles();

            if (articles.Count == 0)
            {
                ConsoleHelper.DisplayInfo("Aucun article disponible.");
            }
            else
            {
                foreach (var article in articles)
                {
                    Console.WriteLine($"[ID: {article.Id}] {article.Title}");
                    Console.WriteLine($"  Créé le: {article.CreatedAt:dd/MM/yyyy HH:mm:ss}");
                    Console.WriteLine($"  Commentaires: {article.Comments.Count}");
                    ConsoleHelper.DisplaySeparator();
                }
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }


        private void CreateArticle()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("CRÉER UN NOUVEL ARTICLE");

            string title = ConsoleHelper.ReadInput("Titre de l'article: ");
            string content = ConsoleHelper.ReadInput("Contenu de l'article: ");

            var article = articleService.CreateArticle(title, content);
            ConsoleHelper.DisplaySuccess($"Article créé avec succès (ID: {article.Id})");
            ConsoleHelper.PressAnyKeyToContinue();
        }


        private void ViewArticle()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("DÉTAIL D'UN ARTICLE");

            int articleId = ConsoleHelper.ReadInt("Entrez l'ID de l'article: ");
            var article = articleService.GetArticleById(articleId);

            Console.Clear();
            ConsoleHelper.DisplayTitle($"ARTICLE #{article.Id}");
            Console.WriteLine($"Titre: {article.Title}");
            Console.WriteLine($"Contenu: {article.Content}");
            Console.WriteLine($"Créé le: {article.CreatedAt:dd/MM/yyyy HH:mm:ss}");

            if (article.UpdatedAt.HasValue)
                Console.WriteLine($"Modifié le: {article.UpdatedAt:dd/MM/yyyy HH:mm:ss}");

            ConsoleHelper.DisplaySeparator();
            Console.WriteLine($"\nCOMMENTAIRES ({article.Comments.Count}):\n");

            if (article.Comments.Count == 0)
            {
                Console.WriteLine("Aucun commentaire pour cet article.");
            }
            else
            {
                foreach (var comment in article.Comments)
                {
                    Console.WriteLine($"[ID: {comment.Id}] {comment.Author}");
                    Console.WriteLine($"Le {comment.CreatedAt:dd/MM/yyyy HH:mm:ss}");
                    Console.WriteLine($"Contenu: {comment.Content}");
                    ConsoleHelper.DisplaySeparator();
                }
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }


        private void UpdateArticle()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("MODIFIER UN ARTICLE");

            int articleId = ConsoleHelper.ReadInt("Entrez l'ID de l'article à modifier: ");
            var article = articleService.GetArticleById(articleId);

            Console.WriteLine($"\nArticle actuel: {article.Title}");
            string newTitle = ConsoleHelper.ReadInput("Nouveau titre (ou appuyez sur Entrée pour garder): ");
            if (string.IsNullOrWhiteSpace(newTitle))
                newTitle = article.Title;

            string newContent = ConsoleHelper.ReadInput("Nouveau contenu (ou appuyez sur Entrée pour garder): ");
            if (string.IsNullOrWhiteSpace(newContent))
                newContent = article.Content;

            articleService.UpdateArticle(articleId, newTitle, newContent);
            ConsoleHelper.DisplaySuccess("Article modifié avec succès");
            ConsoleHelper.PressAnyKeyToContinue();
        }

        private void DeleteArticle()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("SUPPRIMER UN ARTICLE");

            int articleId = ConsoleHelper.ReadInt("Entrez l'ID de l'article à supprimer: ");
            var article = articleService.GetArticleById(articleId);

            Console.WriteLine($"\nÊtes-vous sûr de vouloir supprimer: '{article.Title}'?");
            string confirmation = ConsoleHelper.ReadInput("Confirmez (oui/non): ");

            if (confirmation.ToLower() == "oui")
            {
                articleService.DeleteArticle(articleId);
                ConsoleHelper.DisplaySuccess("Article supprimé avec succès");
            }
            else
            {
                ConsoleHelper.DisplayInfo("Suppression annulée");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }

        private void AddComment()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("AJOUTER UN COMMENTAIRE");

            int articleId = ConsoleHelper.ReadInt("Entrez l'ID de l'article: ");
            var article = articleService.GetArticleById(articleId);

            Console.WriteLine($"\nArticle: {article.Title}");
            string author = ConsoleHelper.ReadInput("Nom de l'auteur (anonyme): ");
            if (string.IsNullOrWhiteSpace(author))
                author = "Anonyme";

            string content = ConsoleHelper.ReadInput("Contenu du commentaire: ");

            var comment = commentService.AddComment(articleId, author, content);
            ConsoleHelper.DisplaySuccess($"Commentaire ajouté avec succès (ID: {comment.Id})");
            ConsoleHelper.PressAnyKeyToContinue();
        }

        
        private void DeleteComment()
        {
            Console.Clear();
            ConsoleHelper.DisplayTitle("SUPPRIMER UN COMMENTAIRE");

            int commentId = ConsoleHelper.ReadInt("Entrez l'ID du commentaire à supprimer: ");
            var comment = commentService.GetCommentById(commentId);

            Console.WriteLine($"\nCommentaire: {comment.Author} - {comment.Content}");
            string confirmation = ConsoleHelper.ReadInput("Confirmez la suppression (oui/non): ");

            if (confirmation.ToLower() == "oui")
            {
                commentService.DeleteComment(commentId);
                ConsoleHelper.DisplaySuccess("Commentaire supprimé avec succès");
            }
            else
            {
                ConsoleHelper.DisplayInfo("Suppression annulée");
            }

            ConsoleHelper.PressAnyKeyToContinue();
        }
    }
}
        
    

