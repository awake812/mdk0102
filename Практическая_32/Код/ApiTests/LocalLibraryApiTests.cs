using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ApiTests;

public sealed class LocalLibraryApiTests
{
    private static Uri BaseUri
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("LIBRARY_API_URL")
                ?? "http://localhost:5080";
            return new Uri(configured.EndsWith('/') ? configured : configured + "/");
        }
    }

    [Fact]
    [Trait("Category", "api")]
    public async Task GetBooks_ReturnsSeededBooksFromRunningApi()
    {
        using var client = new HttpClient { BaseAddress = BaseUri };
        using var response = await client.GetAsync("api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.ValueKind == JsonValueKind.Array);
        Assert.True(json.RootElement.GetArrayLength() >= 2);
        Assert.True(json.RootElement[0].TryGetProperty("title", out _));
    }

    [Fact]
    [Trait("Category", "api")]
    public async Task CreateBook_ReturnsCreatedBook()
    {
        using var client = new HttpClient { BaseAddress = BaseUri };
        var book = new
        {
            title = $"API test {Guid.NewGuid():N}",
            author = "API test runner",
            isbn = ($"API-{Guid.NewGuid():N}")[..20]
        };

        using var response = await client.PostAsJsonAsync("api/books", book);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(book.title, json.RootElement.GetProperty("title").GetString());
        Assert.Equal(book.isbn, json.RootElement.GetProperty("isbn").GetString());
    }
}
