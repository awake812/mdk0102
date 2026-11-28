# Практическая работа №26. Десериализация JSON-ответов в объекты C#

**Задание:** JSONPlaceholder Users: десериализация одного пользователя, массива пользователей, вложенных Address и Company.

## Выполнение

Модели JSONPlaceholder пользователя:

```csharp
public sealed record User(
    int Id, string Name, string Username, string Email,
    Address Address, string Phone, string Website, Company Company);
public sealed record Address(string Street, string Suite, string City,
    string Zipcode, Geo Geo);
public sealed record Geo(string Lat, string Lng);
public sealed record Company(string Name, string CatchPhrase, string Bs);
```

Проверяются одиночный объект `/users/1`, массив `/users` и вложенные `Address`/`Company`. Десериализация выполняется через `System.Text.Json` (`PropertyNameCaseInsensitive = true`) либо Newtonsoft.Json, как указано в методичке. Добавлены проверки на `null` и наличие вложенных полей.

## Результат
Описаны запросы, ожидаемые статусы и проверки. Внешние API-проверки являются сетевыми: для фактического подтверждения нужно выполнить запросы и сохранить скриншоты/экспорт коллекции (№23) либо вывод `dotnet test` (№24–26). Ответы сервиса не подменяются заранее придуманными фактическими результатами.
