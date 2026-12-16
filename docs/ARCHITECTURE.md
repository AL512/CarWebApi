# Архитектура CarWebApi

Каталог стран, брендов и автомобилей. Запись и чтение идут через команды и запросы MediatR. Решения зафиксированы в `docs/adr/`. Дорожка, по которой код пришёл к этому виду, — в `docs/ROADMAP.md`.

## Сейчас

Один процесс и три сборки на `net10.0` (`Directory.Build.props`, `global.json`).

- `CarWebApi` — HTTP: `Program.cs`, контроллеры, middleware, Swagger, Dockerfile, `appsettings.json`. Контроллер вызывает только `IMediator`.
- `CarWebApi.Application` — команды и запросы, валидаторы FluentValidation, `ValidationBehavior`, модели и интерфейсы репозиториев. Ссылки на EF Core нет.
- `CarWebApi.Infrastructure` — `CarApiDbContext`, конфигурации сущностей, миграция `InitialCreateForPostgres`, `ICarRepository`, `IBrandRepository`, `ICountryRepository`.

API ссылается на Application и Infrastructure. Infrastructure ссылается на Application.

Список машин — `GET /api/cars`. Необязательные параметры: `minPower`, `maxPower`, `minPrice`, `maxPrice`, `pageNumber` (по умолчанию 1), `pageSize` (по умолчанию 20, не больше 100), `sortBy` (`name`, `pow`, `price`), `sortDir` (`asc`, `desc`). Неизвестный `sortBy` даёт 400. Элемент списка: `id`, `name`, `pow`, `price`, `brand`. Страница читается запросом к набору `Cars` в `CarRepository`.

Остальные маршруты: `GET` и `POST` коллекции, `GET /{id}`, `PUT` и `DELETE /{id}` для `/api/cars`, `/api/brands` и `/api/countries`. Создание возвращает 201 и `Guid`.

`CustomExceptionHandlerMiddleware` отдаёт `application/problem+json`. 400 — ошибка валидации с `propertyName` и `errorMessage`. 404 — `NotFoundException` без текста исключения. 500 — заголовок «An unexpected error occurred.». Валидаторы регистрируются из сборки Application и выполняются в `ValidationBehavior`.

Миграция и сид выполняются только при `Database:ApplyMigrations=true`. В `appsettings.json` флаг выключен. Docker Compose и тесты включают его. Ошибка миграции пишется в лог и прерывает старт.

`GET /health/live` отвечает, пока процесс жив. `GET /health/ready` проверяет подключение к базе.

Пароль базы не лежит в `appsettings.json`. Строка подключения приходит из `DatabaseConfig__PostgreSQLConnection`: локальный профиль — `CarWebApi/Properties/launchSettings.json`, контейнер — `docker-compose.yml`. Образ базы — `postgres:16`. При старте процесс не копирует `appsettings.json` и `NLog.config` в общие каталоги.

Поведение проверяют `tests/CarWebApi.Tests`: `WebApplicationFactory` и Testcontainers PostgreSQL 16. CI (`.github/workflows/ci.yml`) делает restore, сборку Release и `dotnet test`.

Каталог закрыт JWT Bearer. Логи пишет NLog в консоль и файл. Таргет Elasticsearch в `nlog.config` закомментирован. Если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, тот же процесс шлёт трассы, метрики и логи `ILogger` в коллектор.

## Аутентификация

`GET`, `POST`, `PUT` и `DELETE` на `/api/cars`, `/api/brands` и `/api/countries` требуют `Authorization: Bearer` ([0006](adr/0006-jwt-bearer.md)). Нет токена или подпись неверна — 401. Токен — JWT HS256 с `iat` и `exp`. Разница `exp` и `iat` не больше срока из окружения. `GET /health/live` и `GET /health/ready` без токена.

Секрет подписи — `Jwt__SigningKey`, не короче 32 байт. Срок — `Jwt__Lifetime`, TimeSpan. Оба приходят из окружения, в `appsettings.json` их нет. Учёток, ролей и refresh-токена нет. В Development `GET /auth/token` без токена возвращает демонстрационный JWT на этот срок. Вне Development метод не регистрируется. Swagger принимает токен из этого ответа. Отдельного входа в API нет.

## Наблюдаемость

Если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, API шлёт один поток OTLP в OpenTelemetry Collector ([0007](adr/0007-otel-collector.md)). Процесс не знает адресов Tempo, Loki и Prometheus. Без переменной экспорт не включается: локальный `dotnet run` и `dotnet test` коллектор не требуют.

В потоке — трассы ASP.NET Core и `HttpClient`, метрики рантайма и HTTP, логи `ILogger`. Коллектор кладёт трассы в Tempo, логи в Loki и отдаёт метрики Prometheus. Сам коллектор опрашивает `GET /health/ready`. Grafana связывает метрику, трассу и лог по `traceId`. Дашборды: HTTP, health, логи. Alertmanager получает алерты только от Prometheus: `/health/ready` не отвечает, растёт доля ответов 5xx, база недоступна.

NLog остаётся локальным файлом и консолью. Закомментированный таргет Elasticsearch не используется.
