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

- `GET /api/cars` — страница автомобилей. Необязательный query: `minPower`, `maxPower`, `minPrice`, `maxPrice`, `pageNumber` (по умолчанию 1), `pageSize` (по умолчанию 20, от 1 до 100), `sortBy` (`name`, `pow`, `price`), `sortDir` (`asc`, `desc`). Ответ: `items`, `totalCount`, `pageNumber`, `pageSize`. Элемент: `id`, `name`, `pow`, `price`, `brand`
- `GET /api/cars/{id}` — карточка автомобиля
- `POST /api/cars` — создание, ответ 201, id и заголовок `Location`
- `PUT /api/cars` — изменение, ответ 204
- `DELETE /api/cars/{id}` — удаление, ответ 204

### Brands

- `GET /api/brands`
- `GET /api/brands/{id}`
- `POST /api/brands` — ответ 201 и id
- `PUT /api/brands` — ответ 204
- `DELETE /api/brands/{id}` — ответ 204

### Countries

- `GET /api/countries`
- `GET /api/countries/{id}`
- `POST /api/countries` — ответ 201 и id
- `PUT /api/countries` — ответ 204
- `DELETE /api/countries/{id}` — ответ 204

### Health

- `GET /health/live` — процесс жив
- `GET /health/ready` — база принимает подключения

Пробы ходят по HTTP. Перенаправление на HTTPS пропускает `/health` и `/auth` и выключено в среде Testing.

## Аутентификация

[ADR 0006](docs/adr/0006-jwt-bearer.md): `GET`, `POST`, `PUT` и `DELETE` для `/api/cars`, `/api/brands` и `/api/countries` требуют `Authorization: Bearer`. Нет токена или подпись неверна — 401. `GET /health/live` и `GET /health/ready` остаются открытыми.

Токен — JWT HS256. Проверяются подпись, наличие `iat` и `exp` и разница `exp` − `iat`: она не больше `Jwt__Lifetime`. Допуск по часам — 30 секунд. Секрет — `Jwt__SigningKey`, не короче 32 байт. Оба значения приходят из окружения, в `appsettings.json` их нет. Учётных записей, ролей и refresh token нет. Нет ключа или срока — процесс не стартует.

В Development `GET /auth/token` без токена возвращает демонстрационный JWT. В Swagger вызовите его и вставьте тело ответа в Authorize, без слова `Bearer`. Вне Development метод не регистрируется. Отдельного входа в API нет.

## Наблюдаемость

NLog пишет Info и выше в файл (`C:/ProgramData/CarWebApi/Logs` на Windows, `/var/log/CarWebApi` в Linux) и Error и выше в консоль. Строки запроса и ответа из `Program` остаются в этом файле. [ADR 0007](docs/adr/0007-otel-collector.md): если задан `OTEL_EXPORTER_OTLP_ENDPOINT`, API экспортирует traces, metrics и logs `ILogger` одним потоком OTLP в OpenTelemetry Collector. Ресурс — `CarWebApi`. Процесс не знает адресов Tempo, Loki и Prometheus. Без переменной экспорт выключен, `dotnet test` коллектор не поднимает.

Compose задаёт `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317` и протокол `grpc`, затем поднимает Collector, Tempo, Loki, Prometheus, Alertmanager и Grafana. Collector раз в 15 секунд опрашивает `GET http://carwebapi:5050/health/ready` и отдаёт метрики Prometheus на порту 8889. Grafana связывает metric, trace и log по `traceId`. В папке CarWebApi три дашборда: HTTP (запросы в секунду, доля 5xx, p95, запросы по маршрутам), health и logs. На панели логов фильтры уровня, текста и `trace_id`. Alertmanager получает алерты только от Prometheus: проверка `/health/ready` даёт ошибки, доля ответов 5xx вне `/health` выше 5% пять минут, проверка ready получает класс 5xx.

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

Compose собирает образ API, стартует `postgres:16` (том `postgres16_data`) и стек наблюдаемости, применяет миграцию и заполняет каталог, когда таблица стран пуста. Данные тома, инициализированные PostgreSQL 17, с этим образом несовместимы.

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
