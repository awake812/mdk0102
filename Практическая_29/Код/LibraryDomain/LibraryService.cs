using Microsoft.EntityFrameworkCore;

namespace LibraryDomain;

public sealed class LibraryService
{
    private readonly LibraryDbContext db;
    private readonly Serilog.ILogger? logger;

    public LibraryService(LibraryDbContext db, Serilog.ILogger? logger = null)
    {
        this.db = db;
        this.logger = logger;
    }
    public async Task<Book> AddBookAsync(Book book, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Title is required");
        if (string.IsNullOrWhiteSpace(book.Isbn)) throw new ArgumentException("ISBN is required");
        if (await db.Books.AnyAsync(x => x.Isbn == book.Isbn, ct))
        {
            logger?.Warning("Duplicate ISBN {Isbn}", book.Isbn);
            throw new InvalidOperationException("Duplicate ISBN");
        }
        db.Books.Add(book);
        await db.SaveChangesAsync(ct);
        logger?.Information("Added book {Title} with ISBN {Isbn}", book.Title, book.Isbn);
        return book;
    }

    public Task<List<Book>> GetAllBooksAsync(CancellationToken ct = default) =>
        db.Books.OrderBy(x => x.Title).ToListAsync(ct);

    public async Task BorrowBookAsync(int id, CancellationToken ct = default)
    {
        var book = await db.Books.SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException("Book not found");
        if (book.IsBorrowed) throw new InvalidOperationException("Book is already borrowed");
        book.IsBorrowed = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteBookAsync(int id, CancellationToken ct = default)
    {
        var book = await db.Books.SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException("Book not found");
        if (book.IsBorrowed) throw new InvalidOperationException("Cannot delete a borrowed book");
        db.Books.Remove(book);
        await db.SaveChangesAsync(ct);
    }
}
