# CurrencyRates.RatesWorkerService

Фоновый сервис: периодически забирает курсы с [CBR XML_daily](http://www.cbr.ru/scripts/XML_daily.asp) и делает upsert в таблицу `currency`.

## Что делает

- `RatesSyncWorker` (`BackgroundService`) по интервалу
- HTTP через `IHttpClientFactory`, ответ декодируется как **windows-1251**
- Парсер: `CharCode`, `Name`, `Value`, `Nominal` → `rate = Value / Nominal`
- Id валюты = `CharCode` (как в Migration / Finance)
- Retry: 3 попытки с backoff 2s / 5s / 10s; ошибки логируются, процесс не падает
- Без своих EF migrations (схема — MigrationService)

## Структура

```
src/
  CurrencyRates.RatesWorker/
tests/
  CurrencyRates.RatesWorker.UnitTests/   — unit-тесты CbrXmlParser
Dockerfile
```

## Конфигурация

| Ключ | Описание | По умолчанию |
|------|----------|--------------|
| `ConnectionStrings:DefaultConnection` | PostgreSQL | — |
| `Cbr:Url` | URL CBR XML | `http://www.cbr.ru/scripts/XML_daily.asp` |
| `Cbr:Interval` | Период синхронизации | `01:00:00` |

Переменные окружения: `ConnectionStrings__DefaultConnection`, `Cbr__Url`, `Cbr__Interval`.

## Локальный запуск

1. Postgres + MigrationService уже применены
2. Проверьте connection string в `appsettings.json` / user-secrets
3. Запуск:

```bash
dotnet run --project src/CurrencyRates.RatesWorker
```

## Тесты

```bash
dotnet test
```

## Docker

```bash
docker build -t currencyrates-rates-worker .
```

В Orchestrator сервис `worker` стартует после успешного `migration`.

## .NET

`net8.0` (MSVS 2022)
