# Практическая работа №27. Интеграционный тест сервиса с базой данных SQLite

**Задание:** Библиотека книг: Book (Title, Author, Isbn, IsBorrowed), уникальный ISBN; AddBookAsync, GetAllBooksAsync, BorrowBookAsync, DeleteBookAsync.

## Решение

Сущность `Book` содержит `Id`, `Title`, `Author`, `Isbn`, `IsBorrowed`. В EF Core настроен уникальный индекс ISBN и ограничения длины строк. `LibraryService` реализует:
- `AddBookAsync`: добавляет книгу; дубликат ISBN приводит к исключению.
- `GetAllBooksAsync`: возвращает книги по алфавиту названия.
- `BorrowBookAsync`: выдаёт книгу; повторная выдача запрещена.
- `DeleteBookAsync`: запрещает удалять выданную книгу.

Интеграционные тесты используют SQLite in-memory с открытым соединением на время теста, создают схему через `EnsureCreatedAsync`, проверяют CRUD и негативные сценарии. Это реальная SQLite in-memory БД, не мок.

## Проверка и артефакты
- №27: `dotnet test` должен показать успешные SQLite integration tests.
- №28: запустить API, затем `k6 run load-test/load-test.js`; приложить вывод k6.
- №29: запустить тесты и приложить файл лога с уровнями Information/Warning.
- №30: приложить `results.trx`, `coveragereport/index.html` и `Summary.txt`.

Фактические проценты покрытия, время ответа и результаты нагрузочного теста можно указывать только после запуска в вашей среде.
