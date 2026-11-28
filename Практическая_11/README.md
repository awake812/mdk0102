# Практическая работа №11. Mocking методов, свойств и проверка вызовов (Verify)

**Задание:** мокировать `SendEmail()` и свойство `EmailCount`; проверить увеличение счётчика после успешной отправки.

## Реализация

В `src/LibraryDomain/UserService.cs` добавлены интерфейс `IEmailClient` и `EmailNotificationService`. Сервис отправляет письмо и увеличивает `EmailCount` только после того, как `SendEmail()` завершился без исключения.

В `src/LibraryTests/UnitAndMoqTests.cs` реализованы проверки:
- успешная отправка вызывает `SendEmail()` один раз и увеличивает счётчик;
- исходное значение счётчика сохраняется и увеличивается на единицу;
- при ошибке отправки счётчик не меняется;
- некорректный адрес не вызывает отправку.

Используются `Setup`, `SetupGet`, `SetupProperty`, `Verify`, `VerifySet`, `Times.Once`, `Times.Never`.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~EmailNotification"
```
