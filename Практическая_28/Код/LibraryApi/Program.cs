using LibraryDomain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(builder.Configuration["urls"] ?? "http://localhost:5080");
builder.Services.AddDbContext<LibraryDbContext>(o => o.UseSqlite("Data Source=library.db"));
builder.Services.AddScoped<LibraryService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.EnsureCreated();
    if (!db.Books.Any())
    {
        db.Books.AddRange(
            new Book { Title = "Clean Code", Author = "Robert Martin", Isbn = "9780132350884" },
            new Book { Title = "The Pragmatic Programmer", Author = "David Thomas", Isbn = "9780135957059" },
            new Book { Title = "Refactoring", Author = "Martin Fowler", Isbn = "9780201485677" });
        db.SaveChanges();
    }
}
app.MapGet("/api/books", async (LibraryService service) => Results.Ok(await service.GetAllBooksAsync()));
app.MapPost("/api/books", async (Book book, LibraryService service) =>
{
    try { return Results.Created("/api/books", await service.AddBookAsync(book)); }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
    catch (InvalidOperationException ex) { return Results.Conflict(new { error = ex.Message }); }
});
app.Run();

public partial class Program { }
