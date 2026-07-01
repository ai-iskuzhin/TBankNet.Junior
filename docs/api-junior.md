# T-API — «Джуниор» (школьные карты)

Справочник по методам T-API T-Bank «Джуниор», на которые опирается `TBankNet.Junior`.

- **Базовый адрес (Production):** `https://gost-openapi.tbank.ru/`
- **Авторизация:** `Authorization: Bearer <API_TOKEN>` **и** ГОСТ mTLS-сертификат
  ([certificates/mtls](https://developer.tbank.ru/docs/intro/manuals/certificates/mtls)).
- **Трассировка:** заголовок `X-Request-Id` (UUID).
- **Scopes:** `H2H`
- **RPS:** 1 запрос в секунду на каждый метод.

> ⚠️ Без ГОСТ mTLS-сертификата ни один метод не работает. Сертификат настраивается на `HttpClient`.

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

**Тело:** `{ "schools": [ { ... } ] }` (≤ 100). Точная схема элемента в документации не детализирована;
`TBankJuniorSchoolToCreate` выводит поля из модели школы (`form`, `type`, `number`, `name`, `city`, `externalId`).

**Ответ `200`:** `{ "schools": [ { "id": 1 } ] }` — ID созданных школ.

## `DELETE /api/v3/sc/partner/schools` — удалить школу

Клиент: `DeleteSchoolAsync`.

**Query:** `id` (int64) — обязательный. **Ответ `200`:** пустой объект.
