# Практическая работа №14. Автоматизация сценария входа на сайт

**Задание:** Автоматизация стандартного сценария входа на тестовую страницу.

## Реализация

Сценарий: открыть страницу входа, заполнить логин и пароль, нажать Login, проверить результат. Используется локальная учебная форма; тестовые данные `student@example.test` / `Passw0rd!` не являются реальными учётными данными.

```csharp
driver.Navigate().GoToUrl(TestPages.LoginUrl);
driver.FindElement(By.Id("username")).SendKeys("student@example.test");
driver.FindElement(By.Id("password")).SendKeys("Passw0rd!");
driver.FindElement(By.Id("loginBtn")).Click();
Assert.Contains("dashboard", driver.Url);
Assert.True(driver.FindElement(By.Id("welcome")).Displayed);
```
Страница демонстрационная и реализует клиентскую имитацию входа, а не серверную аутентификацию.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
