# Практическая работа №31. Первый workflow GitHub Actions для юнит-тестов

**Задание:** workflow запускает unit-тесты на push и публикует TRX-артефакт.

## Реализация

Задание варианта 1 реализовано в `.github/workflows/ci.yml`: workflow запускается при `push` в `main` или `master`, матричный job `tests` выполняет набор `unit` и публикует TRX-артефакт `trx-unit` через `actions/upload-artifact`. Самостоятельный шаблон workflow сохранён в `docs/workflows/practice31-unit-tests.yml`.

## Запуск локально

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Category=unit" --logger "trx;LogFileName=results.trx" --results-directory TestResults
```

## Подтверждение

Чтобы получить реальный GitHub Actions run и артефакт, опубликуйте комплект в собственный репозиторий и выполните push в ветку `main` или `master`. Ссылка/скриншот реального запуска добавляются после этого; заранее вымышленных результатов нет.
