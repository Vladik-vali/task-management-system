# Тестирование

## 1. Модульные тесты
Проект: `tests/TaskManagement.UnitTests`. Используют InMemory-БД. Запуск: `dotnet test`.

Покрытие:
- TaskServiceTests — валидация задач.
- ProjectServiceTests — CRUD проектов, дубликаты.
- TaskCrudServiceTests — создание задач, переходы статусов, назначение.
- AnalyticsServiceTests — статистика, просроченные задачи.
- ContractTests — модели данных.

## 2. Интеграционные тесты
Проект: `tests/TaskManagement.IntegrationTests`. Используют `WebApplicationFactory` с InMemory-БД.
Покрытие: авторизация, защищённые маршруты, CRUD, обработка ошибок.

## 3. Запуск
```bash
dotnet build
dotnet test
```

## 4. Изоляция БД
Интеграционные тесты используют InMemory-БД, поэтому не зависят от рабочей PostgreSQL.

## 5. Результаты
После выполнения dotnet test все тесты проходят (см. скриншот в отчёте).