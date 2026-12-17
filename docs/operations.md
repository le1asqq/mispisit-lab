# Запуск и обслуживание

## Развёртывание

На компьютере нужны Git и Docker Desktop. Порт 8080 свободен.

```
git clone -b lab7 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose up -d
```

Сайт: http://localhost:8080

Проверка контейнеров:

```
docker compose ps
```

У app образ с тегом 0.0.7. У db состояние healthy.

## Обновление версии

В docker-compose.yml у сервиса app меняется только тег образа. Строка name остаётся mispisit-vasileva, том dbdata не удаляется. Затем:

```
docker compose pull
docker compose up -d
```

Теги 0.0.1–0.0.6 не перезаписывают.

## Резервная копия

```
docker compose run --rm backup
```

Файл появляется в папке backup/app.sql. Эту папку в Git не добавляют.

## Восстановление

```
docker compose up -d db
docker compose run --rm restore
docker compose up -d
```

Полная очистка базы перед восстановлением, если нужно начать с пустого тома:

```
docker compose down -v
docker compose up -d db
docker compose run --rm restore
docker compose up -d
```

## План восстановления после сбоя

| Сбой | Как заметить | Что делать | Время | Потеря данных |
|------|----------------|------------|-------|----------------|
| Упало приложение | Сайт не открывается, в docker compose ps у app не running | docker compose up -d | 2 минуты | Нет |
| Повреждена база | Страницы очереди отвечают ошибкой | docker compose down, docker compose up -d db, docker compose run --rm restore, docker compose up -d | 10 минут | С момента последней копии |
| Неудачное обновление | После смены тега страница не открывается | В docker-compose.yml вернуть тег 0.0.6, затем docker compose up -d. Если база уже изменена, восстановить её из backup/app.sql | 10 минут | С момента последней копии |
| Потерян сервер | Компьютер или Docker недоступны | Поставить Docker на другой компьютер, выполнить команды из раздела «Развёртывание», положить сохранённый app.sql в папку backup и выполнить восстановление | 30 минут | С момента последней копии, которая хранилась не на этом сервере |
