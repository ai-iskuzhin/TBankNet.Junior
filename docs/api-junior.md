# T-API — «Джуниор» (школьные карты)

Справочник по методам T-API T-Bank «Джуниор», на которые опирается `TBankNet.Junior`.

- **Базовый адрес (Production):** `https://gost-openapi.tbank.ru/`
- **Базовый адрес (Sandbox):** `https://business.tbank.ru/openapi/sandbox/secured/`
- **Авторизация:** `Authorization: Bearer <API_TOKEN>` **и** ГОСТ mTLS-сертификат
  ([certificates/mtls](https://developer.tbank.ru/docs/intro/manuals/certificates/mtls)).
- **Трассировка:** заголовок `X-Request-Id` (UUID). Возвращается в ответе на **каждый** запрос —
  сервер эхом отдаёт значение из запроса, а если оно не задано, генерирует своё. Значение доступно в
  `response.Metadata.RequestId` и в `Headers["X-Request-Id"]`.
- **Scopes:** `H2H`
- **RPS:** 1 запрос в секунду на каждый метод.

> ⚠️ Без ГОСТ mTLS-сертификата ни один метод не работает в **боевой** среде. Сертификат настраивается на `HttpClient`.

## Песочница

Песочница позволяет проверить интеграцию без боевых доступов.

- **Базовый адрес:** `https://business.tbank.ru/openapi/sandbox/secured/`
  (в SDK — `TBankJuniorEnvironment.Sandbox`).
- **Авторизация:** только Bearer-токен `TBankSandboxToken`. **mTLS-сертификат не требуется.**
- Методы возвращают фиксированные тестовые данные независимо от входных параметров.

```csharp
using var httpClient = new HttpClient(); // без mTLS-обработчика
var client = new TBankJuniorClient(httpClient, new TBankJuniorClientOptions
{
    ApiToken = "TBankSandboxToken",
    Environment = TBankJuniorEnvironment.Sandbox,
});

var schools = await client.GetSchoolsAsync();
```

Интеграционные тесты против песочницы лежат в `tests/TBankNet.Junior.IntegrationTests` и по умолчанию
пропускаются. Чтобы прогнать их против реальной песочницы:

```bash
TBANK_JUNIOR_SANDBOX_TESTS=1 dotnet test tests/TBankNet.Junior.IntegrationTests
```

## Тело ошибки (`TBankJuniorError`)

Для статусов вне диапазона 2xx (`400`, `401`, `403`, `422`, `429`, `500`).

| Поле | Тип | Обяз. |
| --- | --- | --- |
| `errorCode` | string ≤ 50 | да |
| `errorId` | string ≤ 50 | да |
| `errorMessage` | string ≤ 400 | да |
| `errorDetails` | object | нет |

## `GET /api/v3/sc/school-cards` — список школьных карт

Клиент: `GetSchoolCardsAsync`.

**Query:** `from` (date-time, UTC, включительно), `to` (date-time, UTC, включительно) — оба обязательны.

**Ответ `200`:** `{ "cards": [ ... ] }` (≤ 1000). Поля карты (`TBankJuniorSchoolCard`):

| Поле | Тип |
| --- | --- |
| `date` | date-time |
| `uid` | string |
| `school` | string |
| `class` | string |
| `childBirthDate` | date (`yyyy-MM-dd`) |
| `childLastName` / `childFirstName` / `childMiddleName` | string |
| `parentLastName` / `parentFirstName` / `parentMiddleName` | string |
| `parentPhone` | string |
| `externalId` | string |
| `pan` | string (номер карты) |
| `hpan` | string (хэш номера карты) |

## `GET /api/v3/sc/partner/schools` — список школ

Клиент: `GetSchoolsAsync`.

**Ответ `200`:** `{ "schools": [ ... ] }` (≤ 1000). Поля школы (`TBankJuniorSchool`):

| Поле | Тип |
| --- | --- |
| `id` | int64 |
| `form` | string |
| `type` | string |
| `number` | string |
| `name` | string |
| `city` | string |
| `externalId` | string |
| `created` / `updated` | date-time |

## `POST /api/v3/sc/partner/schools` — создать школы

Клиент: `CreateSchoolsAsync`.

**Тело:** `{ "schools": [ { ... } ] }` (≤ 100). Поля элемента: `form`, `type`, `number`, `name`, `city`,
`externalId` (модель школы без `id`, `created`, `updated`) — соответствует `TBankJuniorSchoolToCreate`.

**Ответ `200`:** `{ "schools": [ { "id": 1 } ] }` — ID созданных школ.

## `DELETE /api/v3/sc/partner/schools` — удалить школу

Клиент: `DeleteSchoolAsync`.

**Query:** `id` (int64) — обязательный. **Ответ `200`:** пустой объект.
