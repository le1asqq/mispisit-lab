# AGENTS.md

Стек: .NET 8, Razor Pages, Entity Framework Core 8.0.11, PostgreSQL 16, Bootstrap 5.3.3.
Запуск: docker compose up -d, адрес http://localhost:8080.
Проверка: сценарий docs/testing.md.
Структура: Pages — страницы, Models и Services — талон и события, Pages/Migrations — миграции, docs — документация.

Правила:
- структуру базы меняют только новой миграцией, старые миграции не правят;
- теги опубликованных образов не перезаписывают;
- папку backup и пароли в репозиторий не добавляют;
- после изменения кода проходят сценарий docs/testing.md.
