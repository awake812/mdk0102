# Практическая работа №30. Отчетность в тестах. TRX и артефакты CI

**Задание:** Сохранить TRX, найти самый долгий тест; покрытие Html;TextSummary, покрытие сервиса не менее 80%.

## Решение

Команды выполнения (из корня solution):
```bash
# TRX для всех тестовых проектов
dotnet test src/MDK0102.sln -c Release --logger "trx;LogFileName=results.trx" --results-directory TestResults

# Отдельный запуск тестов LibraryTests с покрытием
dotnet test src/LibraryTests/LibraryTests.csproj -c Release --collect:"XPlat Code Coverage" --results-directory TestResults/Coverage

# Установить генератор отчёта (один раз)
dotnet tool install --global dotnet-reportgenerator-globaltool

# Сгенерировать HTML и текстовую сводку
reportgenerator -reports:"TestResults/Coverage/**/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:"Html;TextSummary"
```
Открыть `coveragereport/index.html`; в `Summary.txt` проверить покрытие `LibraryService` и подтвердить значение ≥ 80%. Если ниже 80%, дописать тесты и повторить запуск. Самый долгий тест определяется по `duration` в TRX (не назначается заранее). Сохранить TRX, HTML-отчёт и текстовую сводку в артефакты; не утверждать 80% до получения реального отчёта.

## Проверка и артефакты
- №27: `dotnet test` должен показать успешные SQLite integration tests.
- №28: запустить API, затем `k6 run load-test/load-test.js`; приложить вывод k6.
- №29: запустить тесты и приложить файл лога с уровнями Information/Warning.
- №30: приложить `results.trx`, `coveragereport/index.html` и `Summary.txt`.

Фактические проценты покрытия, время ответа и результаты нагрузочного теста можно указывать только после запуска в вашей среде.
