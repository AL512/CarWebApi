# Дорожная карта

Ветки отрезаются от `main` по порядку. Следующая начинается после мержа предыдущей. ADR 0001–0007 уже приняты и в этих PR не переписываются. Новое решение получает следующий номер. Если решение меняется, следующая запись ссылается на старую, а у старой статус становится `superseded`.

Контракт HTTP меняют `feat/cars-list-query` и `feat/auth`. Остальные либо не трогают маршруты, либо сохраняют поведение, которое уже покрыто тестами.

| Шаг | Веха | Что делает | ADR |
|---|---|---|---|
| 1 | `docs/architecture` | Эти документы | 0001–0005 |
| 2 | `chore/net10` | `net10.0`, `global.json`, образы SDK и ASP.NET 10, пакеты EF Core 10 | — |
| 3 | `ci/build` | GitHub Actions: restore и build Release | — |
| 4 | `fix/http-pipeline` | Problem Details, регистрация валидаторов, `IMediator` в конструкторе, снятие ответов 401 | — |
| 5 | `feat/cars-list-query` | `GET /api/cars` и пути `/api/brands`, `/api/countries` | 0003 |
| 6 | `test/api` | `WebApplicationFactory`, Testcontainers PostgreSQL, шаг `dotnet test` в CI | 0004 |
| 7 | `refactor/layers` | Проекты API, Application, Infrastructure | 0001, 0002 |
| 8 | `refactor/persistence` | Явные репозитории вместо generic repository и unit of work | — |
| 9 | `chore/runtime` | Флаг миграций, health, секреты из окружения, Postgres 16 | 0005 |
| 10 | `docs/architecture-current` | В `ARCHITECTURE.md` остаётся описание, совпадающее с кодом | — |
| up | `docs/auth-observability` | Аутентификация и наблюдаемость в `ARCHITECTURE.md` и `README.md` | 0006, 0007 |
| 11 | `feat/auth` | JWT на `GET`, `POST`, `PUT` и `DELETE`; `/health` без токена | 0006 |
| 12 | `chore/observability` | OpenTelemetry в коллектор: Tempo, Loki, Prometheus, Alertmanager, Grafana | 0007 |
| 13 | `docs/final-current` | В итоговых документах остаётся описание, совпадающее с кодом | — |
