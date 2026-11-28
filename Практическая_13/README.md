# Практическая работа №13. Поиск элементов на странице с помощью различных локаторов

**Задание:** Найти поле для ввода логина по ID.

## Реализация

Вариант 1 требует найти поле логина по `ID`. В тестовой странице поле имеет `id="username"`.

```csharp
[Fact]
public void UsernameField_IsFoundById()
{
    driver.Navigate().GoToUrl(TestPages.LoginUrl);
    var username = driver.FindElement(By.Id("username"));
    Assert.True(username.Displayed);
    Assert.Equal("text", username.GetAttribute("type"));
}
```
В README дополнительно описаны локаторы `Name`, `ClassName`, `TagName`, `LinkText`, `PartialLinkText`, CSS и XPath; основной проверяемый вариант — ID.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
