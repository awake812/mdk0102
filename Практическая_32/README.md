# Практическая работа №32. Интеграция API- и UI-тестов в pipeline

**Задание:** два job: API-тесты с поднятием сервера и UI-тесты в headless Chrome; API-отчёт публикуется артефактом.

## Реализация

Рабочая конфигурация расположена в `.github/workflows/practice32-api-ui-tests.yml`; копия сохранена в `docs/workflows/`.
- `api-tests` запускает `LibraryApi` в фоне на `http://127.0.0.1:5080`, ждёт готовности, передаёт `LIBRARY_API_URL` и запускает `ApiTests`; TRX публикуется артефактом.
- `ui-tests` запускает Selenium в headless Chrome через `HEADLESS=true` и публикует собственный TRX.

`LocalLibraryApiTests` использует `LIBRARY_API_URL` и настоящий HTTP-клиент; он обращается к процессу API, поднятому в отдельном job. Для практики 33 итоговый workflow объединён в `.github/workflows/ci.yml`.

## Запуск локально

В первом терминале:
```bash
dotnet run --project src/LibraryApi/LibraryApi.csproj -- --urls http://127.0.0.1:5080
```
Во втором:
```bash
# PowerShell (Windows)
$env:LIBRARY_API_URL = "http://127.0.0.1:5080"
dotnet test src/ApiTests/ApiTests.csproj --filter "FullyQualifiedName~LocalLibraryApiTests"
$env:HEADLESS = "true"
dotnet test src/UiTests/UiTests.csproj

# Bash (Linux/macOS)
LIBRARY_API_URL=http://127.0.0.1:5080 dotnet test src/ApiTests/ApiTests.csproj --filter "FullyQualifiedName~LocalLibraryApiTests"
HEADLESS=true dotnet test src/UiTests/UiTests.csproj
```

## Подтверждение

Для получения реального CI-артефакта опубликуйте комплект в собственный GitHub-репозиторий, выполните push в `main`/`master` или создайте pull request и приложите ссылку/скриншоты результатов. Сгенерированные скриншоты не подделываются.
