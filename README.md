# Car Management API

REST API каталога автомобилей, брендов и стран происхождения. .NET 10, PostgreSQL 16, EF Core 10. Сценарии идут через MediatR. Раскладка трёх проектов описана в [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Возможности

- CRUD для автомобилей, брендов и стран. Методы каталога требуют JWT Bearer, `/health` — нет
- Один список автомобилей: `GET /api/cars` с фильтром, сортировкой и страницей
- Problem Details для ошибок валидации, not-found и неожиданных ошибок
- `GET /health/live` и `GET /health/ready`
- Swagger UI в Development
- Docker Compose с PostgreSQL 16
- Тесты API на Testcontainers

## Стек

| Компонент | Технология |
|---|---|
| Runtime | .NET 10 |
| Database | PostgreSQL 16 |
| ORM | Entity Framework Core 10 |
| Документация API | Swagger |
| Контейнеры | Docker Compose |
| Web server | Kestrel |

## API

### Cars

- `GET /api/cars` — страница автомобилей. Необязательный query: `minPower`, `maxPower`, `minPrice`, `maxPrice`, `pageNumber`, `pageSize`, `sortBy` (`name`, `pow`, `price`), `sortDir` (`asc`, `desc`)
- `GET /api/cars/{id}` — карточка автомобиля
- `POST /api/cars` — создание, ответ 201 и id
- `PUT /api/cars` — изменение
- `DELETE /api/cars/{id}` — удаление

### Brands

- `GET /api/brands`
- `GET /api/brands/{id}`
- `POST /api/brands`
- `PUT /api/brands`
- `DELETE /api/brands/{id}`

### Countries

- `GET /api/countries`
- `GET /api/countries/{id}`
- `POST /api/countries`
- `PUT /api/countries`
- `DELETE /api/countries/{id}`

### Health

- `GET /health/live` — процесс жив
- `GET /health/ready` — база принимает подключения

## Аутентификация

[ADR 0006](docs/adr/0006-jwt-bearer.md): `GET`, `POST`, `PUT` и `DELETE` для `/api/cars`, `/api/brands` и `/api/countries` требуют `Authorization: Bearer`. Нет токена или подпись неверна — 401. `GET /health/live` и `GET /health/ready` остаются открытыми.

Токен — JWT HS256 с claims `iat` и `exp`. Разница `exp` и `iat` не больше `Jwt__Lifetime`. Секрет — `Jwt__SigningKey`, не короче 32 байт. Оба значения приходят из окружения, в `appsettings.json` их нет. Учётных записей, ролей и refresh token нет.

В Development `GET /auth/token` без токена возвращает демонстрационный JWT. В Swagger вызовите его и вставьте тело ответа в Authorize, без слова `Bearer`. Вне Development метод не регистрируется. Отдельного входа в API нет.

## Наблюдаемость

NLog по-прежнему пишет в консоль и файл. [ADR 0007](docs/adr/0007-otel-collector.md): если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, API экспортирует traces, metrics и logs `ILogger` одним потоком OTLP в OpenTelemetry Collector. Процесс не знает адресов Tempo, Loki и Prometheus. Без переменной экспорт выключен, `dotnet test` коллектор не поднимает.

Compose задаёт endpoint и поднимает Collector, Tempo, Loki, Prometheus, Alertmanager и Grafana. Collector опрашивает `GET /health/ready`. Grafana связывает metric, trace и log по `traceId`. Дашборды лежат в папке CarWebApi: HTTP, health и logs. Alertmanager получает алерты только от Prometheus: `/health/ready` не отвечает, растёт доля ответов 5xx, база недоступна.

## Что нужно

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) для Compose и для `dotnet test`
- PostgreSQL 16, если API запускается к базе на хосте

## Запуск

1. Клонировать репозиторий

```bash
git clone https://github.com/AL512/CarWebApi.git
cd CarWebApi
```

2. Задать строку подключения. В `appsettings.json` есть host, database и user, пароля нет. Пароль приходит из переменной окружения `DatabaseConfig__PostgreSQLConnection`.

Launch profile `CarWebApi` в `CarWebApi/Properties/launchSettings.json` уже задаёт эту переменную для локального Postgres (`Password=123`). Docker Compose задаёт ту же переменную сервису `db` и включает `Database__ApplyMigrations`.

Тот же profile и Compose задают `Jwt__SigningKey` и `Jwt__Lifetime` (`01:00:00`). Без них процесс не стартует.

3. Запустить через Docker Compose

```bash
docker compose up --build
```

Compose собирает образ API, стартует `postgres:16`, применяет миграцию и заполняет каталог, когда таблица стран пуста.

4. Открыть API

- HTTP: http://localhost:5050
- HTTPS: https://localhost:7050
- Swagger: https://localhost:7050/swagger
- Grafana: http://localhost:3000 (`admin` / `admin`)
- Prometheus: http://localhost:9090
- Alertmanager: http://localhost:9093

Один раз доверить локальный HTTPS-сертификат:

```bash
dotnet dev-certs https --trust
```

Миграция при старте выполняется только когда `Database:ApplyMigrations` равен `true`. В `appsettings.json` значение `false`. Compose и тестовый хост ставят `true`. Неудачная миграция пишется в лог и останавливает процесс.

## Состав

```text
CarWebApi/                  HTTP host: controllers, middleware, Swagger
CarWebApi.Application/      handlers, validators и models MediatR, интерфейсы repository
CarWebApi.Infrastructure/   EF Core, миграция, реализации repository
tests/CarWebApi.Tests/      WebApplicationFactory и Testcontainers
docs/                       Архитектура и ADR
observability/              Collector, Prometheus, Grafana и дашборды
docker-compose.yml
```

## Лицензия

MIT License.

## Контакт

job@ya-belokrylov.ru
