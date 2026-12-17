# Разработка

## Стек

.NET 8, Razor Pages, Entity Framework Core 8.0.11, PostgreSQL 16, Bootstrap 5.3.3, Docker Compose.

## Папки

| Папка | Что внутри |
|-------|------------|
| Pages | Страницы: главная, очередь, талон, события, помощь, отказ |
| Models | Талон и событие |
| Services | Запись талона и события |
| Pages/Migrations | Миграции базы. Старые файлы не меняют, новое изменение — новый файл |
| Data | Подключение к PostgreSQL |
| docs | Документация |
| backup | Копии базы. В Git не входит |

## Сборка образа

Из корня проекта, Docker Desktop запущен:

```
docker build -t ghcr.io/le1asqq/mispisit-lab1:0.0.7 .
docker compose up -d
```

Публикация для linux/amd64:

```
docker buildx build --platform linux/amd64 -t ghcr.io/le1asqq/mispisit-lab1:0.0.7 --push .
```

Опубликованные теги не пересобирают и не перезаписывают.

## Ветки и коммиты

Каждая лабораторная — ветка labN и Pull Request в main. Ветку после слияния не удаляют. В коммите коротко написано, что изменилось. Папки bin, obj, .vs и backup в коммит не попадают.

## Проверка

После изменения кода проходят сценарий docs/testing.md.

## Ошибки

Ошибку описывают в Issues репозитория: что сделали, что ожидали, что получилось.
