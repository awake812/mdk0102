# Практическая работа №9. Работа с фикстурами данных (Class Fixture, Collection Fixture)

**Тема варианта:** Система кэширования с фикстурами: CacheFixture (IAsyncLifetime), MemoryCacheFixture (IDisposable), DistributedCacheFixture.

## Архитектура фикстур варианта 1

- `CacheFixture` реализует `IAsyncLifetime`: создаёт общий ресурс асинхронно и освобождает его в `DisposeAsync`.
- `MemoryCacheFixture` реализует `IDisposable`: предоставляет `IMemoryCache` на время класса тестов.
- `DistributedCacheFixture`: предоставляет изолированную in-memory реализацию интерфейса `IDistributedCache` для проверки `SetAsync`, `GetAsync` и `RemoveAsync`. Это **не Redis** и не настоящий внешний distributed cache.

```csharp
public sealed class MemoryCacheFixture : IDisposable
{
    public Microsoft.Extensions.Caching.Memory.IMemoryCache Cache { get; } =
        new Microsoft.Extensions.Caching.Memory.MemoryCache(
            new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());

    public void Dispose() => Cache.Dispose();
}

public sealed class SharedCacheCollection : ICollectionFixture<MemoryCacheFixture> { }

[Collection("Shared cache")]
public class SharedCacheTests
{
    private readonly MemoryCacheFixture _fixture;
    public SharedCacheTests(MemoryCacheFixture fixture) => _fixture = fixture;

    [Fact]
    public void Set_ThenGet_ReturnsValue()
    {
        _fixture.Cache.Set("user:1", "Alice");
        Assert.Equal("Alice", _fixture.Cache.Get<string>("user:1"));
    }
}
```

`ClassFixture` подходит для ресурса, общего внутри одного test class; `CollectionFixture` — для общего ресурса между несколькими классами. Не вызывать `Dispose` фикстуры вручную из тестов: жизненным циклом управляет xUnit.

Дополнительно `CacheFixtureTests`, `SharedCacheTests` и `DistributedCacheFixtureTests` помечены категорией `unit`, поэтому включаются в unit-набор CI. `DistributedCacheFixtureTests` проверяет запись, чтение и удаление байтового значения через `IDistributedCache`.

## Связанные исходники
Основной код тестовых проектов находится в `../src/LibraryDomain` и `../src/LibraryTests`; решение открывается файлом `../src/MDK0102.sln`.
