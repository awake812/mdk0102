# Практическая работа №17. Обработка алертов и всплывающих окон (popups) в Selenium

**Задание:** Обработка простого JavaScript alert нажатием OK.

## Реализация

Для варианта 1 используется простой JavaScript alert: нажать кнопку, проверить текст диалога и принять его нажатием OK. Дополнительный тест демонстрирует работу с confirm и prompt.

```csharp
driver.FindElement(By.Id("alertBtn")).Click();
var alert = driver.SwitchTo().Alert();
Assert.Equal("Привет!", alert.Text);
alert.Accept();

driver.FindElement(By.Id("confirmBtn")).Click();
driver.SwitchTo().Alert().Dismiss();
Assert.Equal("Отменено", driver.FindElement(By.Id("result")).Text);

driver.FindElement(By.Id("promptBtn")).Click();
var prompt = driver.SwitchTo().Alert();
prompt.SendKeys("Тест");
prompt.Accept();
Assert.Equal("Тест", driver.FindElement(By.Id("result")).Text);
```
После каждого диалога тест проверяет результат на странице.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
