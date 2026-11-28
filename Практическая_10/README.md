# Практическая работа №10. Изоляция класса тестирования с помощью Moq

**Задание:** протестировать `UserService`, изолировав `IUserRepository` и `IEmailSender`.

## Реализация

Класс `UserService` находится в `src/LibraryDomain/UserService.cs`. Тесты Moq расположены в `src/LibraryTests/UnitAndMoqTests.cs`.

Сценарии:
1. Новый email: `FindByEmail` возвращает `null`, репозиторий получает `Add`, отправитель получает `SendWelcome`.
2. Дубликат email: `Register` выбрасывает `InvalidOperationException`, `Add` и `SendWelcome` не вызываются.
3. Некорректный email: `ArgumentException`, зависимости не вызываются.

Используются `Mock<T>`, `Setup`, `Returns`, `Verify`, `Times.Once`, `Times.Never`, `It.Is<T>`.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~UserRegister"
```
