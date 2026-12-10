# Deal Radar

Deal Radar — консольное приложение на C#/.NET, которое получает цены товаров
от партнёрских HTTP API и приводит ответы к единой доменной модели `Offer`.
Приложение читает список товаров и провайдеров из JSON-конфига, параллельно
отправляет запросы и сообщает результат по каждому источнику.

На текущем этапе реализован MR1: конфигурация, CLI, HTTP-клиент, опрос
провайдеров и адаптер для `provider-a`. Следующие этапы добавят адаптеры B и C,
выбор лучшего предложения, историю цен, алерты и отчёты.

## Быстрый старт

Нужен .NET SDK 10 или новее.

```bash
dotnet build
dotnet run --project src/DealRadar.App -- --config config/config.example.json --product headphones-x
```

Проверить все товары из конфигурации:

```bash
dotnet run --project src/DealRadar.App -- --config config/config.example.json --all
```

Перед запуском проверки в отдельном окне можно поднять mock-сервер:

```bash
dotnet run --project src/DealRadar.App -- mockserver --port 8085
```

Порт `0` позволяет выбрать свободный порт автоматически:

```bash
dotnet run --project src/DealRadar.App -- mockserver --port 0
```

## Параметры CLI

| Параметр | Назначение |
|---|---|
| `--config` | Путь к JSON-конфигурации. Обязателен. |
| `--product` | Проверить один товар из конфигурации. |
| `--all` | Проверить все товары. Нельзя использовать вместе с `--product`. |
| `--output-format` | Будущий формат отчёта; сейчас сохраняется для совместимости CLI. |
| `--output-path` | Будущий путь к отчёту. |
| `--notify-file` | Будущий файл уведомлений. |

Нужно указать ровно один режим проверки: `--product <id>` или `--all`.
Относительные пути разрешаются относительно текущей рабочей директории.

## Конфигурация

Пример находится в [config/config.example.json](config/config.example.json):

```json
{
  "timeoutMs": 2000,
  "retryCount": 2,
  "currency": "RUB",
  "providers": [
    { "id": "provider-a", "url": "http://localhost:8085/provider-a/offers" }
  ],
  "products": [
    { "id": "headphones-x", "targetPriceMinor": 700000 }
  ]
}
```

`amountMinor` и `targetPriceMinor` хранят цену в минимальных единицах валюты,
например `7490.00 RUB` — это `749000` копеек. Числа с плавающей точкой для
денег не используются.

При чтении конфигурация проверяется до начала опроса:

- `timeoutMs` должен быть больше нуля;
- `retryCount` не может быть отрицательным;
- валюта, списки товаров и провайдеров должны быть заданы;
- идентификаторы товаров и провайдеров не должны повторяться;
- целевая цена не может быть отрицательной;
- URL провайдера должен быть абсолютным HTTP/HTTPS-адресом.

## Опрос провайдеров

Один запрос соответствует паре «товар + провайдер». `ProviderPoller` создаёт
такие запросы для выбранных товаров, запускает их параллельно и возвращает
`ProductResponse` для каждой пары.

`DealRadarClient` отвечает за общую HTTP-логику:

- timeout применяется к каждой попытке;
- повторяются ответы `429` и `5xx`;
- для `429` учитывается `Retry-After`;
- для `5xx` используется возрастающая задержка;
- задержки и timeout работают через `TimeProvider`, поэтому их можно проверять
  без ожидания реального времени.

Специфика формата конкретного API находится в адаптере. Сейчас подключён
`ProviderAAdapter`, который обрабатывает плоский ответ:

```json
{
  "title": "Наушники X (a)",
  "price": 749000,
  "currency": "RUB",
  "deliveryDays": 2,
  "inStock": true,
  "link": "https://partner-a.example/headphones-x"
}
```

Результат преобразуется в общую модель:

```text
Offer
├── ProductId
├── ProviderId
├── Title
├── Price: Money(AmountMinor, Currency)
├── DeliveryDays
├── InStock
└── Url
```

Если в конфигурации указан провайдер без зарегистрированного адаптера или он
вернул ошибку, это сохраняется в `ProductResponse.Error`. Ошибка одного
источника не отменяет остальные запросы. Запуск считается успешным, если
получен хотя бы один оффер.

## Пример результата

Для конфигурации с `provider-a`, `provider-b` и `provider-c`, когда реализован
только адаптер A, вывод будет примерно таким:

```text
provider-a: получен оффер для headphones-x: 749000 RUB, доставка 2 дн.
provider-b для headphones-x: Не найден адаптер для провайдера 'provider-b'.
provider-c для headphones-x: Не найден адаптер для провайдера 'provider-c'.
```

## Коды завершения

| Код | Значение |
|---|---|
| `0` | Получен хотя бы один оффер. Частичные ошибки провайдеров допустимы. |
| `1` | Ни один провайдер не вернул оффер или произошла непредвиденная ошибка. |
| `2` | Некорректные аргументы CLI или невалидные параметры конфигурации. |

Сообщения приложения выводятся через `ILogger` и `ConsoleLogger`.

## Структура проекта

```text
src/DealRadar.App/
├── Cli/             # команды и обработка кодов завершения
├── Client/          # HTTP-клиент, фабрика, ClientConfig и адаптеры
├── Configuration/   # чтение и валидация JSON-конфига
├── Domain/          # Product, Provider, Money, Offer
├── Logging/         # ILogger и ConsoleLogger
├── Mock/            # готовый mock-сервер партнёров
├── Polling/         # ProductRequest, ProductResponse, ProviderPoller
└── Reporting/       # заготовки форматов отчётов
```

## Проверки

```bash
dotnet build
dotnet test
dotnet format --verify-no-changes
```

Тестовые проекты находятся в `src/DealRadar.Tests` и
`src/DealRadar.IntegrationTests`. Mock-сервер также можно запускать из кода
через `MockPartnerServer.Start(0)`, чтобы получить свободный порт для проверки.
