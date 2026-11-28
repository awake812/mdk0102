# Практическая работа №6. Написание параметризированных тестов в xUnit

**Задание:** `StringUtilities`: `IsPalindrome`, `ReverseString`, `CountVowels`.

## Реализация

Тесты `Practice06ParameterizedTests` демонстрируют три способа предоставления данных:
- `InlineData` — примеры входной и ожидаемой строки для `ReverseString`;
- `MemberData` — наборы для `IsPalindrome`;
- `ClassData` — отдельный класс `VowelCountCases` с вариантами для `CountVowels`.

Реализация находится в `src/LibraryDomain/PracticeUtilities.cs`.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "FullyQualifiedName~Practice06ParameterizedTests"
```
