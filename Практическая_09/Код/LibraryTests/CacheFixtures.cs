using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace LibraryTests;

public sealed class CacheFixture : IAsyncLifetime
{
    public MemoryCache Cache { get; private set; } = null!;

    public Task InitializeAsync()
    {
        Cache = new MemoryCache(new MemoryCacheOptions());
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Cache.Dispose();
        return Task.CompletedTask;
    }
}

public sealed class MemoryCacheFixture : IDisposable
{
    public MemoryCache Cache { get; } = new(new MemoryCacheOptions());

    public void Dispose() => Cache.Dispose();
}

/// <summary>
/// Учебная in-memory реализация IDistributedCache для изолированных тестов.
/// Это не Redis и не внешний распределённый сервер.
/// </summary>
public sealed class InMemoryDistributedCache : IDistributedCache
{
    private readonly ConcurrentDictionary<string, byte[]> _data = new(StringComparer.Ordinal);

    public byte[]? Get(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return _data.TryGetValue(key, out var value) ? value.ToArray() : null;
    }

    public Task<byte[]?> GetAsync(string key, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        return Task.FromResult(Get(key));
    }

    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);
        _data[key] = value.ToArray();
    }

    public Task SetAsync(
        string key,
        byte[] value,
        DistributedCacheEntryOptions options,
        CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        Set(key, value, options);
        return Task.CompletedTask;
    }

    public void Refresh(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        // В тестовой реализации нет TTL, поэтому обновлять нечего.
    }

    public Task RefreshAsync(string key, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        Refresh(key);
        return Task.CompletedTask;
    }

    public void Remove(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        _data.TryRemove(key, out _);
    }

    public Task RemoveAsync(string key, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        Remove(key);
        return Task.CompletedTask;
    }

    public void Clear() => _data.Clear();
}

public sealed class DistributedCacheFixture : IDisposable
{
    public InMemoryDistributedCache Cache { get; } = new();

    public void Dispose() => Cache.Clear();
}

[CollectionDefinition("Shared cache")]
public sealed class SharedCacheCollection : ICollectionFixture<MemoryCacheFixture> { }

[Trait("Category", "unit")]
[Collection("Shared cache")]
public sealed class SharedCacheTests(MemoryCacheFixture fixture)
{
    [Fact]
    public void MemoryCache_IsSharedWithinCollection()
    {
        fixture.Cache.Set("shared-key", "shared-value");
        Assert.Equal("shared-value", fixture.Cache.Get<string>("shared-key"));
    }
}

[Trait("Category", "unit")]
public sealed class AsyncCacheFixtureTests(CacheFixture fixture) : IClassFixture<CacheFixture>
{
    [Fact]
    public void AsyncFixture_CachesValue()
    {
        fixture.Cache.Set("async-key", "async-value");
        Assert.Equal("async-value", fixture.Cache.Get<string>("async-key"));
    }
}

[Trait("Category", "unit")]
public sealed class CacheFixtureTests(CacheFixture fixture) : IClassFixture<CacheFixture>
{
    [Fact]
    public void ClassFixture_CachesValue()
    {
        fixture.Cache.Set("class-key", 42);
        Assert.Equal(42, fixture.Cache.Get<int>("class-key"));
    }
}

[Trait("Category", "unit")]
public sealed class DistributedCacheFixtureTests(DistributedCacheFixture fixture)
    : IClassFixture<DistributedCacheFixture>
{
    [Fact]
    public async Task DistributedCache_SetGetAndRemove_Works()
    {
        var value = System.Text.Encoding.UTF8.GetBytes("cache-value");
        var options = new DistributedCacheEntryOptions();

        await fixture.Cache.SetAsync("user:1", value, options);

        var actual = await fixture.Cache.GetAsync("user:1");
        Assert.NotNull(actual);
        Assert.Equal("cache-value", System.Text.Encoding.UTF8.GetString(actual));

        await fixture.Cache.RemoveAsync("user:1");
        Assert.Null(await fixture.Cache.GetAsync("user:1"));
    }
}
