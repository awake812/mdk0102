# Практическая работа №7. Тестирование исключений с помощью Assert.Throws

**Задание:** `Calculator`: `Divide`, `SquareRoot`, `Factorial`.

## Реализация

Позитивные и негативные сценарии находятся в `Practice04To08Tests`:
- `Divide`: положительные/отрицательные значения, ноль в знаменателе;
- `SquareRoot`: корректный корень и отрицательный аргумент;
- `Factorial`: 0, 1, 5, отрицательное значение и переполнение `int`.

Исключения проверяются через `Assert.Throws<T>`, в том числе `DivideByZeroException`, `ArgumentOutOfRangeException` и `OverflowException`.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~Practice04To08Tests"
```
