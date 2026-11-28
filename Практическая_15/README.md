# Практическая работа №15. Обработка динамических элементов с помощью WebDriverWait

**Задание:** Дождаться появления кнопки «Start», нажать её и проверить появление текста «Completed».

## Реализация

Локальная страница добавляет кнопку `Start` через 900 мс. Явное ожидание находит кнопку, тест нажимает её и ожидает текст `Completed`.

```csharp
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(8));
var start = wait.Until(d => d.FindElements(By.Id("startButton")).FirstOrDefault(e => e.Displayed));
start!.Click();
var completed = wait.Until(d => d.FindElements(By.Id("completedMessage")).FirstOrDefault(e => e.Displayed));
Assert.Equal("Completed", completed!.Text);
```
Также рассмотрен Fluent Wait с интервалом опроса и обработкой `NoSuchElementException`. Не следует заменять ожидания произвольным `Thread.Sleep`.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
