using LibraryDomain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibraryTests;

[Trait("Category", "integration")]
public sealed class LibraryServiceSqliteTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private LibraryDbContext _db = null!;
    private LibraryService _service = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(_connection).Options;
        _db = new LibraryDbContext(options);
        await _db.Database.EnsureCreatedAsync();
        _service = new LibraryService(_db);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task AddBook_ThenGet_ReturnsBook()
    {
        await _service.AddBookAsync(new Book { Title = "Clean Code", Author = "Robert Martin", Isbn = "9780132350884" });
        var books = await _service.GetAllBooksAsync();
        Assert.Single(books);
        Assert.Equal("Clean Code", books[0].Title);
    }

    [Fact]
    public async Task AddDuplicateIsbn_Throws()
    {
        await _service.AddBookAsync(new Book { Title = "A", Author = "Author", Isbn = "same" });
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AddBookAsync(new Book { Title = "B", Author = "Author", Isbn = "same" }));
    }

    [Fact]
    public async Task BorrowTwice_Throws()
    {
        var book = await _service.AddBookAsync(new Book { Title = "A", Author = "Author", Isbn = "one" });
        await _service.BorrowBookAsync(book.Id);
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.BorrowBookAsync(book.Id));
    }

    [Fact]
    public async Task DeleteBorrowedBook_Throws()
    {
        var book = await _service.AddBookAsync(new Book { Title = "A", Author = "Author", Isbn = "one" });
        await _service.BorrowBookAsync(book.Id);
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteBookAsync(book.Id));
    }

    [Fact]
    public async Task GetAllBooks_ReturnsSortedByTitle()
    {
        await _service.AddBookAsync(new Book { Title = "Zebra", Author = "A", Isbn = "z" });
        await _service.AddBookAsync(new Book { Title = "Alpha", Author = "B", Isbn = "a" });
        var books = await _service.GetAllBooksAsync();
        Assert.Equal(new[] { "Alpha", "Zebra" }, books.Select(x => x.Title));
    }

    [Fact]
    public async Task DeleteAvailableBook_RemovesIt()
    {
        var book = await _service.AddBookAsync(new Book { Title = "A", Author = "A", Isbn = "delete" });
        await _service.DeleteBookAsync(book.Id);
        Assert.Empty(await _service.GetAllBooksAsync());
    }

    [Fact]
    public async Task BorrowMissingBook_Throws()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.BorrowBookAsync(999));
    }

    [Fact]
    public async Task DeleteMissingBook_Throws()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteBookAsync(999));
    }

    [Fact]
    public async Task AddBook_EmptyTitle_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddBookAsync(new Book { Title = " ", Author = "A", Isbn = "x" }));
    }

    [Fact]
    public async Task AddBook_EmptyIsbn_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddBookAsync(new Book { Title = "A", Author = "A", Isbn = "" }));
    }
}
