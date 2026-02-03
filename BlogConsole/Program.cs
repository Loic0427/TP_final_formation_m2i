using BlogConsole.Models;
using BlogConsole.Services;
using BlogConsole.UI;
using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();








//







//var comment1 = new Comment("Alice", "Super article !");
//var comment2 = new Comment("Bob", "Très intéressant");


//Article article1 = new Article("JS", "Tuto", new List<Comment> { comment1 });

//Article article2 = new Article("C#", "Tuto", new List<Comment> { comment2 });



//Console.WriteLine(article1);
//Console.WriteLine(article2);







//










var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
