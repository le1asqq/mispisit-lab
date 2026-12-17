# SmartQueue

Система электронной очереди для сервисного центра.  
Дисциплина: методы и средства проектирования информационных систем  
Студент: Васильева А.С., гр. ИСТбд-41

Docker-образ: `ghcr.io/le1asqq/mispisit-lab1` (теги 0.0.1–0.0.4, linux/amd64 и linux/arm64).

## Версии

| Тег | Содержание |
|-----|------------|
| 0.0.1 | Стартовая веб-страница, версия 0.0.1 |
| 0.0.2 | Талон, очередь, отказ; данные в памяти |
| 0.0.3 | Те же страницы; PostgreSQL; docker compose |
| 0.0.4 | Те же функции и база; интерфейс Bootstrap, версия 0.0.4 |
| 0.0.5 | ЛР4 + страница «События», уведомление о создании талона |
| 0.0.6 | Поле «Приоритет», миграции, резервная копия и восстановление |
| 0.0.7 | Страница «Помощь» и документация в папке docs |

Репозиторий: https://github.com/le1asqq/mispisit-lab  
Пакеты: https://github.com/le1asqq?tab=packages

## Запуск 0.0.1

```
docker pull ghcr.io/le1asqq/mispisit-lab1:0.0.1
docker run --rm -p 8080:8080 ghcr.io/le1asqq/mispisit-lab1:0.0.1
```

Сайт: http://localhost:8080

## Запуск 0.0.2

```
docker pull ghcr.io/le1asqq/mispisit-lab1:0.0.2
docker run --rm -p 8080:8080 ghcr.io/le1asqq/mispisit-lab1:0.0.2
```

Сайт: http://localhost:8080  
Ветка: `lab2`

## Запуск 0.0.3

```
git clone -b lab3 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose up -d
```

Сайт: http://localhost:8080  
Образ в compose: `ghcr.io/le1asqq/mispisit-lab1:0.0.3`  
Ветка: `lab3`

## Запуск 0.0.4

```
git clone -b lab4 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose up -d
```

Сайт: http://localhost:8080  
Образ в compose: `ghcr.io/le1asqq/mispisit-lab1:0.0.4`  
Ветка: `lab4`  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/НОМЕР

Проверка сохранения данных:

```
docker compose down
docker compose up -d
```

### Запуск 0.0.5

```
git clone -b lab5 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose pull
docker compose up -d
```

Сайт: http://localhost:8080. Страница событий: http://localhost:8080/events  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/5

---

## Запуск 0.0.6

```
git clone -b lab5 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose up -d
```

Создайте один талон. Затем:
```
git checkout lab6
docker compose up -d
```
Сайт: http://localhost:8080  
Образ в compose: `ghcr.io/le1asqq/mispisit-lab1:0.0.6`  
Ветка: `lab6`  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/6

Копия и восстановление:
```
docker compose run --rm backup
docker compose down -v
docker compose up -d db
docker compose run --rm restore
docker compose up -d
```

## Запуск 0.0.7

```
git clone -b lab7 https://github.com/le1asqq/mispisit-lab.git
cd mispisit-lab
docker compose up -d
```
Сайт: http://localhost:8080  
Страница помощи: http://localhost:8080/help  
Образ в compose: `ghcr.io/le1asqq/mispisit-lab1:0.0.7`  
Ветка: `lab7`  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/7

