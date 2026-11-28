# Практическая работа №18. Работа с iframes в Selenium WebDriver

**Задание:** Ввести текст в поле внутри iframe, найденного по имени.

## Реализация

Тест переключается в iframe по атрибуту name=`demoFrame`, находит поле по `name="message"`, вводит текст и проверяет значение. Затем возвращается к основному документу.

```csharp
driver.Navigate().GoToUrl(TestPages.IframeUrl);
var frame = driver.FindElement(By.Name("demoFrame"));
driver.SwitchTo().Frame(frame);
var input = driver.FindElement(By.Name("message"));
input.SendKeys("Hello iframe");
Assert.Equal("Hello iframe", input.GetAttribute("value"));
driver.SwitchTo().DefaultContent();
Assert.True(driver.FindElement(By.Id("mainPageMarker")).Displayed);
```
Важно: поиск элемента внутри iframe до `SwitchTo().Frame()` должен завершаться ошибкой; после `DefaultContent()` доступен основной документ.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
