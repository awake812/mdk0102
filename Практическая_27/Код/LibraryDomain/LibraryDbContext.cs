using Microsoft.EntityFrameworkCore;

namespace LibraryDomain;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();
        book.Property(x => x.Title).HasMaxLength(200).IsRequired();
        book.Property(x => x.Author).HasMaxLength(150).IsRequired();
        book.Property(x => x.Isbn).HasMaxLength(20).IsRequired();
        book.HasIndex(x => x.Isbn).IsUnique();
    }
}
