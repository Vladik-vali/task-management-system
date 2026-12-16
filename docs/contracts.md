# Контракты API

## Авторизация
- `POST /api/auth/login` — вход (Username, Password), возвращает JWT-токен, роль, имя.
- `GET /api/auth/me` — информация о текущем пользователе.

## Проекты
- `GET /api/projects` — список проектов (доступно всем авторизованным).
- `POST /api/projects` — создание проекта (Admin). Тело: `{ title, description }`.
- `PUT /api/projects/{id}` — редактирование (Admin).
- `DELETE /api/projects/{id}` — удаление (Admin).
- `POST /api/projects/{id}/archive` — архивирование (Admin).
- `POST /api/projects/{id}/complete` — завершение (Admin).

## Задачи
- `GET /api/tasks?assigneeId=` — список задач (фильтр по исполнителю).
- `POST /api/tasks` — создание (Admin). Тело: `CreateTaskRequest`.
- `PUT /api/tasks/{id}` — обновление (Admin/User).
- `PUT /api/tasks/{id}/assign` — назначение исполнителя (Admin). Тело: `{ userId }`.
- `DELETE /api/tasks/{id}` — удаление (Admin).

## Пользователи
- `GET /api/users` — список пользователей (авторизованные).
- `POST /api/users` — создание (Admin). Тело: `{ name, email, password }`.
- `DELETE /api/users/{id}` — удаление (Admin), запрещено для Admin и если есть задачи.

## Аналитика
- `GET /api/analytics/project/{projectId}` — аналитика проекта (авторизованные).

## Коды ошибок
- 400 — неверные данные.
- 401 — нет авторизации.
- 403 — недостаточно прав.
- 404 — не найдено.
- 409 — конфликт (дубликат).
- 500 — внутренняя ошибка.