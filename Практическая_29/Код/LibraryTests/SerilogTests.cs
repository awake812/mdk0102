using LibraryDomain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Xunit;

namespace LibraryTests;

[Trait("Category", "integration")]
public sealed class SerilogTests
{
    [Fact]
    public async Task AddBook_LogsInformationAndDuplicateLogsWarning()
    {
        var logPath = Path.Combine(Path.GetTempPath(), $"library-{Guid.NewGuid():N}.log");
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<LibraryDbContext>().UseSqlite(connection).Options;
        await using var db = new LibraryDbContext(options);
        await db.Database.EnsureCreatedAsync();
        using var logger = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.File(logPath).CreateLogger();
        var service = new LibraryService(db, logger);

        try
        {
            await service.AddBookAsync(new Book { Title = "Clean Code", Author = "Robert Martin", Isbn = "isbn-1" });
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AddBookAsync(new Book { Title = "Duplicate", Author = "Other", Isbn = "isbn-1" }));
            logger.Dispose();
            var output = await File.ReadAllTextAsync(logPath);
            Assert.Contains("Clean Code", output);
            Assert.Contains("isbn-1", output);
            Assert.Contains("[WRN]", output);
        }
        finally
        {
            if (File.Exists(logPath)) File.Delete(logPath);
        }
    }
}
