# Практическая работа №24. Написание автотестов для GET-запросов с использованием RestSharp

**Задание:** JSONPlaceholder Users API: GET /users, GET /users/{id}, GET /users/{id}/posts, GET /users/{id}/todos.

## Выполнение

Созданы RestSharp-тесты GET:
- `GET /users` — 200, список не пуст, у каждого пользователя есть `id`, `name`, `email`.
- `GET /users/1` — 200, `id == 1`.
- `GET /users/1/posts` — 200, все записи связаны с `userId == 1`.
- `GET /users/1/todos` — 200, все записи связаны с `userId == 1`.
Пример:

```csharp
var client = new RestClient("https://jsonplaceholder.typicode.com");
var response = await client.ExecuteAsync(new RestRequest("/users", Method.Get));
Assert.Equal(HttpStatusCode.OK, response.StatusCode);
var users = JsonSerializer.Deserialize<List<User>>(response.Content!);
Assert.NotEmpty(users!);
```
Модели `User`, `Post`, `Todo` содержат соответствующие JSON-поля. Тесты требуют интернет-доступа к JSONPlaceholder.

## Результат
Описаны запросы, ожидаемые статусы и проверки. Внешние API-проверки являются сетевыми: для фактического подтверждения нужно выполнить запросы и сохранить скриншоты/экспорт коллекции (№23) либо вывод `dotnet test` (№24–26). Ответы сервиса не подменяются заранее придуманными фактическими результатами.
