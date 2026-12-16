# 5. Архитектурная схема

## 1. Общая схема

Для проекта выбрана модульная архитектура.

Диаграмма построена на сайте [planttext.com](https://www.planttext.com/).

![Архитектурная схема ИС управления задачами](../img/architecture.png)

Система построена по клиент-серверной архитектуре с модульным бэкендом.

**Компоненты:**
*   **WPF-клиент** (`TaskManagement.WpfClient`) — настольное приложение.
*   **Сервер API** (`TaskManagement.Api`) — ASP.NET Core Web API.
*   **База данных** — PostgreSQL 17.
*   **Контракты** (`TaskManagement.Contracts`) — общие DTO и интерфейсы.
*   **Сервисы** (`TaskManagement.Api/Services`) — бизнес-логика (CRUD).
*   **Валидация** (`TaskManagement.Tasks` / `TaskManagement.Users`) — вспомогательные сервисы валидации.

## 2. Взаимодействие компонентов

Клиент (WPF) → HTTP/JSON (JWT) → API (Controllers) → Services → AppDbContext → PostgreSQL.

## 3. Модули системы

| Модуль | Ответственность |
| :--- | :--- |
| TaskManagement.Contracts | DTO, интерфейсы сервисов |
| TaskManagement.Api (Controllers) | HTTP-маршруты, авторизация |
| TaskManagement.Api (Services) | CRUD-логика, аналитика |
| TaskManagement.WpfClient | Интерфейс WPF |

## 4. Инструменты

*   C# / .NET 10
*   ASP.NET Core Web API
*   WPF
*   PostgreSQL 17 / Entity Framework Core
*   JWT (авторизация)
*   BCrypt (хеширование паролей)
*   xUnit (тесты)
*   Docker / Docker Compose
*   Git
*   EF Core