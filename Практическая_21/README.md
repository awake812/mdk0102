# Практическая работа №21. Настройка кросс-браузерного тестирования (Chrome, Firefox)

**Задание:** запуск теста в Chrome.

## Реализация

Фабрика драйверов `DriverFactory` поддерживает Chrome и Firefox, а тест `ChromeSmokeTests.HomePage_LoadsInChrome` выполняет обязательный сценарий варианта 1 в Chrome: открывает `https://example.com` и проверяет заголовок `Example Domain`.

Для расширения фабрика также содержит ветку Firefox, но вариант 1 требует только Chrome. В headless CI режим включается переменной `HEADLESS=true`.

## Запуск

```bash
dotnet test src/UiTests/UiTests.csproj --filter "FullyQualifiedName~ChromeSmokeTests"
```

Для запуска нужны .NET SDK 10, установленный Chrome и интернет при первом запуске Selenium Manager.
