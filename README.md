# MDK0102 — решения практических работ

В репозитории собраны решения практических работ №1–33.

## Структура

- `Практическая_01` … `Практическая_33` — решения и материалы соответствующих работ.
- `src` — общий .NET solution с исходным кодом и тестами.
- `load-test` — сценарий нагрузочного тестирования k6.
- `.github/workflows` — CI workflows.

## Запуск .NET-тестов

```bash
dotnet test src/MDK0102.sln
```

## Запуск API

```bash
dotnet run --project src/LibraryApi/LibraryApi.csproj
```

## Запуск k6

```bash
k6 run load-test/load-test.js
```

Для Postman импортируйте коллекцию и environment из папки `Практическая_23`.
