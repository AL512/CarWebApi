# 0007. Телеметрия через OpenTelemetry Collector

- Статус: accepted
- Дата: 2026-12-16

## Контекст

Логи пишет NLog в консоль и файл. Таргет Elasticsearch в `nlog.config` закомментирован. Трасс и метрик нет. `GET /health/live` и `GET /health/ready` уже отвечают о процессе и базе.

Tempo, Loki, Prometheus, Alertmanager и Grafana смотрят сигналы с разных сторон. Если API знает адрес каждой системы, смена стенда меняет `Program.cs`.

`dotnet test` поднимает только API и PostgreSQL в Testcontainers.

## Решение

API экспортирует один поток OTLP в OpenTelemetry Collector. Адрес — `OTEL_EXPORTER_OTLP_ENDPOINT`. Процесс не знает адресов Tempo, Loki и Prometheus.

В потоке: трассы ASP.NET Core и `HttpClient`, метрики рантайма и HTTP, логи `ILogger`. Коллектор кладёт трассы в Tempo, логи в Loki и отдаёт метрики Prometheus. Grafana связывает метрику, трассу и лог по `traceId`.

Alertmanager получает алерты только от Prometheus: `/health/ready` не отвечает, растёт доля ответов 5xx, база недоступна.

NLog остаётся локальным файлом и консолью. Закомментированный таргет Elasticsearch не включается. `dotnet test` стек коллектора не поднимает.

## Последствия

Стенд наблюдаемости живёт рядом с API и Postgres и не входит в тестовый хост. Локальный файл NLog и логи в Loki описывают одни и те же события двумя путями: файл не зависит от коллектора. Правила алертов смотрят на уже существующие health-проверки и на коды ответов, а не на новые эндпоинты.
