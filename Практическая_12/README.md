# Практическая работа №12. Настройка проекта и написание первого UI-теста

**Задание:** Проверка видимости всех пунктов меню навигации на главной странице.

## Реализация

Создан xUnit UI-тест на Selenium WebDriver. Сценарий варианта 1 проверяет видимость всех пунктов меню навигации. Для воспроизводимости в комплекте предусмотрена локальная HTML-страница `test-site/login.html`, поэтому тест не зависит от чужого сайта.

```csharp
[Fact]
public void NavigationMenu_AllItemsAreVisible()
{
    driver.Navigate().GoToUrl(TestPages.LoginUrl);
    foreach (var id in new[] { "menuHome", "menuCatalog", "menuAbout" })
        Assert.True(driver.FindElement(By.Id(id)).Displayed);
}
```
Управление драйвером оформлено через `IDisposable`; после теста вызывается `Quit()`.

## Запуск
Из каталога UI-проекта: `dotnet test`. Требуются .NET SDK 10, установленный Chrome. Selenium Manager загружает совместимый драйвер. При первом запуске нужен доступ в интернет для получения драйвера.
