# SmartQueue

Электронная очередь сервисного центра «УльяновскСервис».  
Дисциплина: методы и средства проектирования информационных систем  
Студент: Васильева А.С., гр. ИСТбд-41

**Лабораторная работа №6.** Версия 0.0.6 встаёт на базу версии 0.0.5. У талона появляется поле «Приоритет». У старых талонов значение «Обычный». Структура базы меняется миграциями Entity Framework Core. Перед обновлением снимается резервная копия.

## Функции

- Получение талона: услуга и приоритет «Обычный» или «Срочный».
- Очередь и карточка талона.
- Отказ, если услуга не указана или посетитель нажимает «Вызвать клиента».
- Страница «События»: запись появляется после создания талона.

## Правила

- Услугу выбирают из списка. Пустое название открывает страницу отказа, талон не создаётся.
- Приоритет по умолчанию — «Обычный». Номер талона выдаёт система.
- После успешного талона в событиях появляется строка «Создан талон».

## Ветка и образ

- Ветка: `lab6`
- Имя проекта Compose: `mispisit-vasileva`
- Образ: `ghcr.io/le1asqq/mispisit-lab1:0.0.6` (linux/amd64)

Репозиторий: https://github.com/le1asqq/mispisit-lab  
Пакеты: https://github.com/le1asqq?tab=packages  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/6  
Журнал версий: [CHANGELOG.md](CHANGELOG.md)

## Запуск

Репозиторий: https://github.com/le1asqq/mispisit-lab  
Ветка: lab6  
Pull Request: https://github.com/le1asqq/mispisit-lab/pull/6  
Образ: ghcr.io/le1asqq/mispisit-lab1:0.0.6
git clone -b lab5 https://github.com/le1asqq/mispisit-lab.git cd mispisit-lab docker compose up -d

Сайт: http://localhost:8080. Создайте один талон.
git checkout lab6 docker compose up -d

На экране версия 0.0.6. Прежний талон на месте, приоритет «Обычный».


## Резервная копия


docker compose run --rm backup docker compose down -v docker compose up -d db docker compose run --rm restore docker compose up -d
Файл копии: `backup/app.sql`. После восстановления тот же талон снова виден.
