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

Клиент (WPF) отправляет HTTP-запросы к API (JSON, JWT-авторизация). Сервер обрабатывает запросы через контроллеры, которые вызывают соответствующие сервисы (`ITaskCrudService`, `IProjectService`, `IUserCrudService`, `IAnalyticsService`). Сервисы работают с базой данных через `AppDbContext` (Entity Framework Core).

## 3. Модули системы

| Модуль | Ответственность | Ключевые элементы |
| :--- | :--- | :--- |
| TaskManagement.Contracts | DTO, интерфейсы сервисов | ITaskCrudService, IProjectService, IUserCrudService, IAnalyticsService, ITaskValidationService, IUserService |
| TaskManagement.Api (Controllers) | HTTP-маршруты, авторизация | TasksController, ProjectsController, UsersController, AnalyticsController, AuthController |
| TaskManagement.Api (Services) | CRUD-логика | TaskCrudService, ProjectService, UserCrudService, AnalyticsService |
| TaskManagement.Tasks | Валидация задач | TaskService (ITaskValidationService) |
| TaskManagement.Users | Валидация пользователей | UserService (IUserService) |
| TaskManagement.WpfClient | Интерфейс WPF | MainWindow, ProjectsWindow, DashboardWindow, AddTaskWindow, EditTaskWindow, UsersWindow, ApiClient |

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