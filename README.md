# Система управления задачами проекта

Приложение для постановки и контроля выполнения задач. Реализует проекты, задачи, исполнителей, приоритеты, сроки и статусы выполнения. Предусматривает поиск, фильтрацию и получение информации о состоянии проекта.

## Требования

* .NET SDK 9
* Git
* PostgreSQL (и pgAdmin 4)

Проверка версии .NET:

```bash
dotnet --version
```

## Получение проекта

```bash
git clone https://github.com/Vladik-vali/task-management-system.git
cd task-management-system
```

## Восстановление зависимостей

```bash
dotnet restore
dotnet ef database update --project src/TaskManagement.Api
```

## Сборка

```bash
dotnet build
```

## Выполнение тестов

```bash
dotnet test
```

## Запуск

Для запуска всего сразу (Служба БД + Сервер + Клиент) используйте файл start-all.bat

**Или запустите по очереди вручную в двух окнах терминала:**
```bash
dotnet run --project src/TaskManagement.Api
dotnet run --project src/TaskManagement.WpfClient
```
При первом запуске сервер автоматически создаст базу данных taskmanagement_db и все необходимые таблицы с помощью Entity Framework

После первого запуска сервера, откройте Query Tool в pgAdmin (в базе taskmanagement_db) и выполните SQL-запрос:
```bash
INSERT INTO public."Users" ("Id", "Name", "Email", "Password")
VALUES ('00000000-0000-0000-0000-000000000001', 'admin', 'admin@mail.com', '12345');
```
## Структура репозитория

```
task-management-system/
├── docs/               # проектная документация
│   └── decisions/      # журнал архитектурных решений (ADR)
├── img/                # схемы и скриншоты
├── src/                # исходный код
│   ├── TaskManagement.Api           # Сервер (API)
│   ├── TaskManagement.Contracts     # Общие модели и DTO
│   ├── TaskManagement.Tasks         # Логика задач
│   ├── TaskManagement.Users         # Логика пользователей
│   └── TaskManagement.WpfClient     # Клиент (WPF)
├── tests/              # тесты (xUnit)
├── start-all.bat       # скрипт для быстрого запуска
├── README.md           # этот файл
├── Etap_1_task-management-system.md   # отчёт по этапу 1
└── Etap_2_task-management-system.md   # отчёт по этапу 2
```

## Инструменты разработки

В проекте используются:

- `.gitignore` — исключение служебных файлов (`bin`, `obj`, `.vs`, `secrets.json` и т.д.)
- `.editorconfig` — единые правила форматирования для всех разработчиков

## Отчёты по этапам

- [Этап 1. Артефакты и протоколы проекта](Etap_1_task-management-system.md)
- [Этап 2. Настройка Git](Etap_2_task-management-system.md)
- [Этап 3. Разработка и интеграция модулей](Etap_3_task-management-system.md)
- [Этап 4. Отладка отдельных модулей](Etap_4_task-management-system.md)
- [Этап 5. Инспекция кода модулей проекта](Etap_5_task-management-system.md)