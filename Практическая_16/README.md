# Практическая работа №16. Сравнение работы Implicit vs Explicit Waits

**Задание:** использовать Implicit Wait для поиска кнопки «Start».

## Реализация

Тест `StartButton_IsFoundUsingImplicitWait` открывает локальную страницу `dynamic.html`. Кнопка `Start` добавляется JavaScript через 900 мс. Перед поиском кнопки устанавливается `ImplicitWait = 5 секунд`; Selenium ожидает появления элемента, затем проверяются его видимость и текст. После проверки неявное ожидание сбрасывается в ноль.

Дополнительно тест `DynamicElement_IsWaitedForExplicitly` демонстрирует `WebDriverWait` для другого динамического элемента.

## Запуск

```bash
dotnet test src/UiTests/UiTests.csproj --filter "FullyQualifiedName~StartButton_IsFoundUsingImplicitWait"
```
