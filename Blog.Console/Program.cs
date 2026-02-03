using BlogConsole.Models;
using BlogConsole.Services;
using BlogConsole.UI;

//var comment1 = new Comment("Alice", "Super article !");
//var comment2 = new Comment("Bob", "Très intéressant");

//Article article1 = new Article("JS", "Tuto", new List<Comment> { comment1 });
//Article article2 = new Article("C#", "Tuto", new List<Comment> { comment2 });

//Console.WriteLine(article1);
//Console.WriteLine(article2);


class Program
{
    static void Main(string[] args)
    {
        // Initialisation des services
        var articleService = new ArticleService();
        var commentService = new CommentService(articleService);

        // Initialisation du menu
        var menu = new ConsoleMenu(articleService, commentService);

        // Lancement de l'application
        menu.Start();
    }
}