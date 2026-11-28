# Практическая работа №20. Создание базового класса (BasePage и BaseTest)

**Задание:** создать `BasePage` с методами `Click`, `EnterText`, `GetText`.

## Реализация

`BasePage` реализован в `src/UiTests/UiTests.cs`. Он содержит общий `IWebDriver`, явное ожидание видимости элемента и методы:
- `Click(By locator)`;
- `EnterText(By locator, string value)`;
- `GetText(By locator)`.

`BaseTest` создаёт драйвер через `DriverFactory` и корректно завершает/освобождает его в `Dispose`. `LoginPage` наследуется от `BasePage`.

## Запуск

```bash
dotnet test src/UiTests/UiTests.csproj --filter "FullyQualifiedName~LoginUiTests"
```
