# Практическая работа №4. Написание первых юнит-тестов с xUnit

**Тема варианта:** Метод bool IsEven(int number) возвращает true для чётных чисел.

## Реализация варианта 1

Метод `NumberUtilities.IsEven(int)` реализован в `src/LibraryDomain/PracticeUtilities.cs`:

```csharp
public static class NumberUtilities
{
    public static bool IsEven(int number) => number % 2 == 0;
}
```

Тесты находятся в `src/LibraryTests/Practice04To08Tests.cs`. Проверяются положительные и отрицательные чётные числа, нечётные числа и ноль.

Запуск из корня комплекта:

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~IsEven"
```

## Связанные исходники
Основной код тестовых проектов находится в `../src/LibraryDomain` и `../src/LibraryTests`; решение открывается файлом `../src/MDK0102.sln`.
