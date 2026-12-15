# Архитектура CarWebApi

Каталог стран, брендов и автомобилей. Запись и чтение идут через команды и запросы MediatR. Решения зафиксированы в `docs/adr/`. Дорожка изменений — в `docs/ROADMAP.md`.

## Сейчас

Один проект `CarWebApi` на `net8.0` (`Directory.Build.props`). Пакеты EF Core — 9.x. PostgreSQL, одна миграция `InitialCreateForPostgres`, Docker Compose.

Слои существуют как папки одного проекта: `Controllers`, `CQRS`, `Database`, `Repositories`, `Models`. Контроллеры вызывают `IMediator`. Рядом лежат generic repository и unit of work. `ValidationBehavior` подключён в DI, валидаторы FluentValidation в DI не зарегистрированы.

Чтение машин:

- `GET /api/Car`
- `POST /api/Car/powerQuery`
- `POST /api/Car/priceQuery`
- `POST /api/Car/detailsQuery`

Карточка машины и бренда объявлена как `GET api/.../id` без фигурных скобок, то есть сегмент пути буквальный. Карточка страны — `GET /api/Country/{id}`. На методах указан ответ 401, схемы аутентификации нет.

`CustomExceptionHandlerMiddleware` в конвейер `Program.cs` не подключён. Контроллеры перехватывают исключения и отдают `Problem(ex.Message)`. При старте приложение копирует `appsettings.json` в каталог общих данных и вызывает `Database.Migrate()`. Пароль базы записан в `appsettings.json` и `docker-compose.yml`. Тестового проекта нет.

## Цель

Один процесс и три сборки, как в [ADR 0001](adr/0001-modular-monolith.md). Платформа — `net10.0`.

Сценарии остаются на MediatR, как в [ADR 0002](adr/0002-cqrs-mediatr.md). Контроллер не обращается к EF и репозиториям. Валидаторы регистрируются из сборки Application и выполняются в `ValidationBehavior`. Ошибки наружу выходят как Problem Details: 400 на ошибку валидации, 404 на `NotFoundException`, 500 без текста исключения.

Список машин — один `GET /api/cars` с фильтрами в query-строке, как в [ADR 0003](adr/0003-car-list-query.md). Коллекции: `/api/cars`, `/api/brands`, `/api/countries`. Карточка: `GET /api/cars/{id}`.

Поведение проверяется на PostgreSQL в Testcontainers, как в [ADR 0004](adr/0004-postgres-tests.md). Миграции при старте выполняются только при `Database:ApplyMigrations=true`, как в [ADR 0005](adr/0005-migrations-on-start.md). Готовность процесса и базы — `GET /health/live` и `GET /health/ready`. Секреты приходят из переменных окружения.

Generic repository и unit of work уходят. Запись идёт через явные методы репозиториев стран, брендов и машин. Страница списка читается отдельным запросом к `DbSet`.

Аутентификация в эту цель не входит. Ответы 401 из контракта снимаются, пока схемы входа нет.
