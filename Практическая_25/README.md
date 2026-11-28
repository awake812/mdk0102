# Практическая работа №25. Написание автотестов для POST PUT DELETE запросов

**Задание:** JSONPlaceholder Posts CRUD: POST `/posts`, PUT `/posts/{id}`, PATCH `/posts/{id}`, DELETE `/posts/{id}`.

## Реализация

Автотест `PostsCrud_ReturnsExpectedStatuses` находится в `src/ApiTests/JsonPlaceholderTests.cs`. Он проверяет не только HTTP-коды, но и тело ответа:
- POST: статус 201, поля `title`, `body`, `userId` и созданный `id`;
- PUT: статус 200 и отражение полного набора обновлённых полей;
- PATCH: статус 200 и новое значение `title`;
- DELETE: статус 200.

JSONPlaceholder — демонстрационный сервис: операции записи имитируются и не изменяют постоянное хранилище.

## Запуск

```bash
dotnet test src/ApiTests/ApiTests.csproj --filter "FullyQualifiedName~PostsCrud_ReturnsExpectedStatuses"
```

Требуется доступ в интернет к `jsonplaceholder.typicode.com`.
