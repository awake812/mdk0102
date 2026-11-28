# Практическая работа №8. Организация тестов в группы с помощью Trait и Category

**Задание:** `OrderManagement`: создание, обновление и отмена заказов; категории Unit, Integration, Smoke, Regression и приоритеты Critical, High, Medium.

## Реализация

Тесты `OrderManagement` находятся в `Practice04To08Tests` и помечены атрибутами `[Trait("Category", ...)]` и `[Trait("Priority", ...)]`:
- `unit` / `medium` — проверка отклонения нулевой и отрицательной суммы;
- `smoke` / `critical` — проверка создания заказа;
- `integration` / `high` — сквозной сценарий создания, обновления и отмены;
- `regression` / `medium` — проверка запрета неверных переходов и неизвестного заказа.

## Запуск

```bash
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Category=smoke"
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Category=regression"
dotnet test src/LibraryTests/LibraryTests.csproj --filter "Priority=critical"
```
