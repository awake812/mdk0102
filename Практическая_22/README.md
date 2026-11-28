# Практическая работа №22. Создание комплексного UI-теста с использованием POM и изученных техник

**Задание:** реализовать тест входа с неверными данными.

## Реализация

Тест `InvalidLogin_ShowsErrorAndDoesNotAuthenticate` находится в `src/UiTests/UiTests.cs`. Он открывает локальную страницу входа через `LoginPage`, вводит неверный email и пароль, нажимает кнопку входа и проверяет:
- отображается сообщение «Неверный логин или пароль»;
- пользователь не считается авторизованным;
- блок приветствия не отображается.

Действия вынесены в Page Object `LoginPage`, который наследуется от `BasePage`. Локальная страница `src/UiTests/test-site/login.html` содержит демонстрационную проверку тестовых credentials.

## Запуск

```bash
dotnet test src/UiTests/UiTests.csproj --filter "FullyQualifiedName~InvalidLogin_ShowsErrorAndDoesNotAuthenticate"
```
