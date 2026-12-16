# Car Management API

REST API for a catalog of cars, brands, and countries of origin. .NET 10, PostgreSQL 16, EF Core 10. Scenarios run through MediatR. The layout of the three projects is described in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Features

- CRUD for cars, brands, and countries
- One car list: `GET /api/cars` with filter, sort, and page
- Problem Details for validation, not-found, and unexpected errors
- `GET /health/live` and `GET /health/ready`
- Swagger UI in Development
- Docker Compose with PostgreSQL 16
- API tests on Testcontainers

## Technology stack

| Component | Technology |
|---|---|
| Runtime | .NET 10 |
| Database | PostgreSQL 16 |
| ORM | Entity Framework Core 10 |
| API docs | Swagger |
| Containers | Docker Compose |
| Web server | Kestrel |

## API

### Cars

- `GET /api/cars` — page of cars. Optional query: `minPower`, `maxPower`, `minPrice`, `maxPrice`, `pageNumber`, `pageSize`, `sortBy` (`name`, `pow`, `price`), `sortDir` (`asc`, `desc`)
- `GET /api/cars/{id}` — car details
- `POST /api/cars` — create, returns 201 and the id
- `PUT /api/cars` — update
- `DELETE /api/cars/{id}` — delete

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

- `GET /health/live` — the process is up
- `GET /health/ready` — the database accepts connections

## Authentication

The running API does not check a token. [ADR 0006](docs/adr/0006-jwt-bearer.md): `feat/auth` will require `Authorization: Bearer` on `GET`, `POST`, `PUT`, and `DELETE` for `/api/cars`, `/api/brands`, and `/api/countries`. A missing or invalid token returns 401. `GET /health/live` and `GET /health/ready` stay open.

The signing key and token lifetime come from the environment, the same way the database password does. There are no user accounts, roles, or refresh tokens: the API checks one shared secret. Swagger in Development accepts that token.

## Observability

The running API logs with NLog to the console and a file. [ADR 0007](docs/adr/0007-otel-collector.md): `chore/observability` will export traces, metrics, and logs in one OTLP stream to an OpenTelemetry Collector. The endpoint is `OTEL_EXPORTER_OTLP_ENDPOINT`. The process does not learn the addresses of Tempo, Loki, or Prometheus.

The collector writes traces to Tempo, logs to Loki, and exposes metrics to Prometheus. Grafana links a metric, a trace, and a log by `traceId`. Alertmanager receives alerts only from Prometheus: `/health/ready` is down, the share of 5xx responses grows, or the database is unreachable.

NLog stays a local file and the console. `dotnet test` does not start the collector stack.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) for Compose and for `dotnet test`
- PostgreSQL 16, if you run the API against a database on the host

## Getting started

1. Clone the repository

```bash
git clone https://github.com/AL512/CarWebApi.git
cd CarWebApi
```

2. Supply the connection string. `appsettings.json` has the host, database, and user, and no password. The password comes from the environment variable `DatabaseConfig__PostgreSQLConnection`.

The `CarWebApi` launch profile in `CarWebApi/Properties/launchSettings.json` already sets that variable for a local Postgres (`Password=123`). Docker Compose sets the same variable for the `db` service and turns on `Database__ApplyMigrations`.

3. Run with Docker Compose

```bash
docker compose up --build
```

Compose builds the API image, starts `postgres:16`, applies the migration, and seeds the catalog when the countries table is empty.

4. Open the API

- HTTP: http://localhost:5050
- HTTPS: https://localhost:7050
- Swagger: https://localhost:7050/swagger

Trust the local HTTPS certificate once:

```bash
dotnet dev-certs https --trust
```

Migrations run on startup only when `Database:ApplyMigrations` is `true`. The value in `appsettings.json` is `false`. Compose and the test host set it to `true`. A failed migration is logged and stops the process.

## Layout

```text
CarWebApi/                  HTTP host: controllers, middleware, Swagger
CarWebApi.Application/      MediatR handlers, validators, models, repository interfaces
CarWebApi.Infrastructure/   EF Core, migration, repository implementations
tests/CarWebApi.Tests/      WebApplicationFactory and Testcontainers
docs/                       Architecture and ADRs
docker-compose.yml
```

## License

MIT License.

## Contact

AL512@mail.ru
