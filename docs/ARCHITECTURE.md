# Архитектура CarWebApi

Каталог стран, брендов и автомобилей. Запись и чтение идут через команды и запросы MediatR. Решения зафиксированы в `docs/adr/`. Дорожка, по которой код пришёл к этому виду, — в `docs/ROADMAP.md`.

## Сейчас

Один процесс и три сборки на `net10.0` (`Directory.Build.props`, `global.json`).

- `CarWebApi` — HTTP: `Program.cs`, контроллеры, middleware, Swagger, Dockerfile, `appsettings.json`. Контроллер переводит тело запроса в команду через AutoMapper и вызывает `IMediator`.
- `CarWebApi.Application` — команды и запросы, валидаторы FluentValidation, `ValidationBehavior`, модели и интерфейсы репозиториев. Ссылки на EF Core нет.
- `CarWebApi.Infrastructure` — `CarApiDbContext`, конфигурации сущностей, миграция `InitialCreateForPostgres`, `ICarRepository`, `IBrandRepository`, `ICountryRepository`.

API ссылается на Application и Infrastructure. Infrastructure ссылается на Application.

Список машин — `GET /api/cars`. Необязательные параметры: `minPower`, `maxPower`, `minPrice`, `maxPrice`, `pageNumber` (по умолчанию 1), `pageSize` (по умолчанию 20, от 1 до 100), `sortBy` (`name`, `pow`, `price`), `sortDir` (`asc`, `desc`). Пустой `sortBy` оставляет порядок выборки. Пустой `sortDir` и `asc` задают возрастание. Неизвестный `sortBy` или `sortDir` даёт 400. Ответ: `items`, `totalCount`, `pageNumber`, `pageSize`. Элемент списка: `id`, `name`, `pow`, `price`, `brand`. Страница читается запросом к набору `Cars` в `CarRepository`.

Остальные маршруты: `GET` и `POST` коллекции, `GET /{id}`, `PUT` и `DELETE /{id}` для `/api/cars`, `/api/brands` и `/api/countries`. Создание возвращает 201, `Guid` и заголовок `Location`. Изменение и удаление возвращают 204.

`CustomExceptionHandlerMiddleware` отдаёт `application/problem+json`. 400 — ошибка валидации с `propertyName` и `errorMessage`. 404 — `NotFoundException` без текста исключения. 500 — заголовок «An unexpected error occurred.». Валидаторы регистрируются из сборки Application и выполняются в `ValidationBehavior`.

Миграция и сид выполняются только при `Database:ApplyMigrations=true`. В `appsettings.json` флаг выключен. Docker Compose и тесты включают его. Сид добавляет страны, бренды и машины, когда таблица стран пуста. Ошибка миграции пишется в лог и прерывает старт.

`GET /health/live` отвечает, пока процесс жив. `GET /health/ready` проверяет подключение к базе через `AddDbContextCheck` с тегом `ready`. Перенаправление на HTTPS включено вне среды Testing и пропускает пути `/health` и `/auth`. В Development включаются Swagger и Swagger UI. `GET /` перенаправляет на `/swagger/index.html`.

Пароль базы не лежит в `appsettings.json`. Строка подключения приходит из `DatabaseConfig__PostgreSQLConnection`: локальный профиль — `CarWebApi/Properties/launchSettings.json`, контейнер — `docker-compose.yml`. Образ базы — `postgres:16`. При старте процесс не копирует `appsettings.json` и `NLog.config` в общие каталоги.

Поведение проверяют `tests/CarWebApi.Tests`: `WebApplicationFactory` и Testcontainers PostgreSQL 16. CI (`.github/workflows/ci.yml`) делает restore, сборку Release и `dotnet test`.

Каталог закрыт JWT Bearer. NLog пишет Info и выше в файл (`C:/ProgramData/CarWebApi/Logs` на Windows, `/var/log/CarWebApi` в Linux) и Error и выше в консоль. Таргет Elasticsearch в `nlog.config` закомментирован. Строки запроса и ответа в `Program` пишутся API NLog в файл. Если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, процесс шлёт трассы, метрики и логи `ILogger` в коллектор.

## Аутентификация

`GET`, `POST`, `PUT` и `DELETE` на `/api/cars`, `/api/brands` и `/api/countries` требуют `Authorization: Bearer` ([0006](adr/0006-jwt-bearer.md)). Нет токена, нет `iat`, подпись неверна или срок вышел — 401. Токен — JWT HS256. Проверяются подпись, наличие `iat` и `exp`, срок жизни и разница `exp` и `iat`: она не больше срока из окружения. Допуск по часам — 30 секунд. `GET /health/live`, `GET /health/ready` и `GET /auth/token` без токена. `Authorize` стоит на контроллерах каталога, отдельной политики на всё приложение нет: `/health`, `/auth`, Swagger и `/` открыты.

Секрет подписи — `Jwt__SigningKey`, не короче 32 байт. Срок — `Jwt__Lifetime`, положительный TimeSpan. Оба приходят из окружения, в `appsettings.json` их нет. Пустой ключ, ключ короче 32 байт или неположительный срок останавливают старт. Учёток, ролей и refresh-токена нет. В Development `GET /auth/token` без токена возвращает демонстрационный JWT на этот срок. Вне Development метод не регистрируется. Swagger принимает токен из этого ответа. Отдельного входа в API нет.

## Наблюдаемость

Если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, API шлёт один поток OTLP в OpenTelemetry Collector ([0007](adr/0007-otel-collector.md)). Ресурс называется `CarWebApi`. Compose задаёт протокол `grpc` и адрес `http://otel-collector:4317`. Процесс не знает адресов Tempo, Loki и Prometheus. Без переменной экспорт не включается: локальный `dotnet run` и `dotnet test` коллектор не требуют.

В потоке — трассы ASP.NET Core и `HttpClient`, метрики рантайма и HTTP, логи `ILogger` (текст сообщения, scope и разобранное состояние). Коллектор кладёт трассы в Tempo, логи в Loki и отдаёт метрики Prometheus на порту 8889. Раз в 15 секунд коллектор вызывает `GET http://carwebapi:5050/health/ready`. Grafana связывает метрику, трассу и лог по `traceId`. В папке CarWebApi три дашборда: HTTP (запросы в секунду, доля 5xx, p95, запросы по маршрутам), health (2xx и 5xx у ready, ошибки и длительность проверки), логи (счётчики уровней и поток `ILogger` с фильтрами уровня, текста и `trace_id`).

Alertmanager получает алерты только от Prometheus. `HealthReadyDown`: за минуту у проверки `/health/ready` есть ошибки. `Http5xxShareHigh`: доля ответов 5xx вне маршрутов `/health` держится выше 5% пять минут. `DatabaseUnreachable`: проверка `/health/ready` получает класс 5xx.

NLog пишет файл и консоль, как описано выше. Закомментированный таргет Elasticsearch не используется.
