using System.Net;
using System.Text.Json;
using RestSharp;
using Xunit;

namespace ApiTests;

public sealed class JsonPlaceholderTests
{
    private readonly RestClient _client = new("https://jsonplaceholder.typicode.com");
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "api")]
    [Trait("Dependency", "external")]
    public async Task GetPosts_ReturnsCollection()
    {
        var response = await _client.ExecuteAsync(new RestRequest("/posts", Method.Get));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(response.Content!);
        Assert.True(json.RootElement.GetArrayLength() > 0);
        Assert.True(json.RootElement[0].TryGetProperty("title", out _));
    }

    [Fact]
    [Trait("Category", "api")]
    [Trait("Dependency", "external")]
    public async Task GetUserAndNestedData_Deserializes()
    {
        var response = await _client.ExecuteAsync(new RestRequest("/users/1", Method.Get));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = JsonSerializer.Deserialize<UserDto>(response.Content!, JsonOptions);
        Assert.NotNull(user);
        Assert.Equal(1, user.Id);
        Assert.NotNull(user.Address);
        Assert.NotNull(user.Company);
    }

    [Fact]
    [Trait("Category", "api")]
    [Trait("Dependency", "external")]
    public async Task GetUsers_DeserializesArray()
    {
        var response = await _client.ExecuteAsync(new RestRequest("/users", Method.Get));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = JsonSerializer.Deserialize<List<UserDto>>(response.Content!, JsonOptions);
        Assert.NotNull(users);
        Assert.NotEmpty(users);
        Assert.All(users, user => Assert.NotNull(user.Address));
        Assert.All(users, user => Assert.NotNull(user.Company));
    }

    [Fact]
    [Trait("Category", "api")]
    [Trait("Dependency", "external")]
    public async Task GetUserPostsAndTodos_AreRelatedToUser()
    {
        var posts = await _client.ExecuteAsync(new RestRequest("/users/1/posts", Method.Get));
        var todos = await _client.ExecuteAsync(new RestRequest("/users/1/todos", Method.Get));
        Assert.Equal(HttpStatusCode.OK, posts.StatusCode);
        Assert.Equal(HttpStatusCode.OK, todos.StatusCode);
        var postItems = JsonSerializer.Deserialize<List<PostDto>>(posts.Content!, JsonOptions)!;
        var todoItems = JsonSerializer.Deserialize<List<TodoDto>>(todos.Content!, JsonOptions)!;
        Assert.NotEmpty(postItems);
        Assert.NotEmpty(todoItems);
        Assert.All(postItems, p => Assert.Equal(1, p.UserId));
        Assert.All(todoItems, t => Assert.Equal(1, t.UserId));
    }

    [Fact]
    [Trait("Category", "api")]
    [Trait("Dependency", "external")]
    public async Task PostsCrud_ReturnsExpectedStatuses()
    {
        var create = new RestRequest("/posts", Method.Post);
        create.AddJsonBody(new { title = "test", body = "body", userId = 1 });
        var created = await _client.ExecuteAsync(create);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(created.Content));
        using (var createdJson = JsonDocument.Parse(created.Content!))
        {
            Assert.Equal("test", createdJson.RootElement.GetProperty("title").GetString());
            Assert.Equal("body", createdJson.RootElement.GetProperty("body").GetString());
            Assert.Equal(1, createdJson.RootElement.GetProperty("userId").GetInt32());
            Assert.True(createdJson.RootElement.GetProperty("id").GetInt32() > 0);
        }

        var put = new RestRequest("/posts/1", Method.Put);
        put.AddJsonBody(new { id = 1, title = "updated", body = "full body", userId = 1 });
        var updated = await _client.ExecuteAsync(put);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        using (var updatedJson = JsonDocument.Parse(updated.Content!))
        {
            Assert.Equal("updated", updatedJson.RootElement.GetProperty("title").GetString());
            Assert.Equal("full body", updatedJson.RootElement.GetProperty("body").GetString());
        }

        var patch = new RestRequest("/posts/1", Method.Patch);
        patch.AddJsonBody(new { title = "partial update" });
        var patched = await _client.ExecuteAsync(patch);
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        using (var patchedJson = JsonDocument.Parse(patched.Content!))
            Assert.Equal("partial update", patchedJson.RootElement.GetProperty("title").GetString());

        var deleted = await _client.ExecuteAsync(new RestRequest("/posts/1", Method.Delete));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }
}
