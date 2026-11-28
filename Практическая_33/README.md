# Практическая работа №33. Итоговый CI-пайплайн проекта

**Задание:** полный pipeline: кэш NuGet, матрица `unit` / `integration` / `api`, сводный TRX-артефакт и CI badge.

## Реализация

Активный итоговый workflow — `.github/workflows/ci.yml`:
1. `build`: checkout, .NET SDK 10, кэш NuGet, restore и build.
2. `tests`: матрица `unit`, `integration`, `api`, `fail-fast: false`. Каждый набор запускается отдельным job и публикует TRX.
3. Для набора `api` pipeline поднимает `LibraryApi`, ожидает `/api/books`, затем запускает `ApiTests` против адреса `http://127.0.0.1:5080`. В этот же набор входят внешние тесты JSONPlaceholder.
4. `summary`: собирает все `trx-*` артефакты, формирует краткую сводку и публикует `all-reports`.

Тесты размечены `[Trait("Category", "unit")]`, `integration` и `api`; набор `unit` дополнительно запускает категории `smoke` и `regression` практики №8. Дополнительно активный workflow `.github/workflows/practice32-api-ui-tests.yml` выполняет требования практики №32. Поэтому при push запускаются итоговый pipeline и отдельный API/UI workflow.

## Badge

После публикации в собственный GitHub-репозиторий замените `USER/REPO`:

```markdown
![CI](https://github.com/USER/REPO/actions/workflows/ci.yml/badge.svg)
```

Не вставляйте badge с чужим репозиторием. Ссылка будет работать после push файла workflow и первого запуска CI.

## Запуск локально

```bash
dotnet restore src/MDK0102.sln
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Category=unit"
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Category=integration"
```

Для API-набора сначала запустите `LibraryApi`, затем:
```bash
# PowerShell:
$env:LIBRARY_API_URL = "http://127.0.0.1:5080"
dotnet test src/ApiTests/ApiTests.csproj --filter "Category=api"

# Bash:
LIBRARY_API_URL=http://127.0.0.1:5080 dotnet test src/ApiTests/ApiTests.csproj --filter "Category=api"
```

## Подтверждение

Фактический run, зеленый badge, TRX и сводный artifact появляются только после push в GitHub. Эти результаты нельзя корректно создать офлайн или заменить искусственными скриншотами.
