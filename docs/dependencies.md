# Зависимости

## Внутренние

```text
- `TaskManagement.Api` → `TaskManagement.Contracts`, `TaskManagement.Tasks`, `TaskManagement.Users`
- `TaskManagement.WpfClient` → `TaskManagement.Contracts`
- `TaskManagement.UnitTests` → `TaskManagement.Api`, `TaskManagement.Contracts`
```

## Внешние

| Зависимость | Назначение |
|---|---|
| .NET 9 | Платформа выполнения |
| ASP.NET Core | Серверный API |
| Entity Framework Core | Доступ к данным |
| SQLite | Хранение данных |
| xUnit | Модульное тестирование |
| Git | Контроль версий |

## Инструменты настройки репозитория

| Инструмент | Назначение |
|---|---|
| `.gitignore` | Исключение служебных файлов и секретов из репозитория |
| `.editorconfig` | Единые правила форматирования для команды |