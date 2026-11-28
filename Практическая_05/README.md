# Практическая работа №5. Использование различных методов Assert в xUnit

**Задание:** класс `StringValidator` с методами `IsPalindrome`, `ReverseString`, `CountWords`.

## Реализация

Реализация находится в `src/LibraryDomain/PracticeUtilities.cs`, тесты — в `src/LibraryTests/Practice04To08Tests.cs`, класс `Practice05AssertTests`.

Тесты проверяют основные результаты и граничные случаи, включая пустой текст, строку из пробелов и `null` для метода `ReverseString`. Использованы разные методы xUnit Assert: `Equal`, `NotEqual`, `True`, `False`, `Null`, `NotNull`, `Contains`, `DoesNotContain`, `IsType`, `IsAssignableFrom`, `Throws`.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~Practice05AssertTests"
```
