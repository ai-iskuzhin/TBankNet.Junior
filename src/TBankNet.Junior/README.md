# TBankNet.Junior

Неофициальный .NET SDK для методов T-API T-Bank «Джуниор» (школьные карты).
Поддерживает `netstandard2.0`, `net8.0` и `net10.0`.

> ⚠️ **Требуется ГОСТ mTLS-сертификат.** Все методы работают только по mTLS в дополнение к Bearer-токену.
> Сертификат настраивается на `HttpClient`, который вы передаёте клиенту. См.
> [certificates/mtls](https://developer.tbank.ru/docs/intro/manuals/certificates/mtls).

> Проект не аффилирован с T-Bank. «T-Bank», «Джуниор» и связанные названия принадлежат их правообладателям.

## Установка

```bash
dotnet add package TBankNet.Junior
```

## Поддерживаемые методы

| Метод T-API | API клиента | HTTP |
| --- | --- | --- |
| Получить список школьных карт | `GetSchoolCardsAsync` | `GET /api/v3/sc/school-cards` |
| Получить список школ | `GetSchoolsAsync` | `GET /api/v3/sc/partner/schools` |
| Создать школы | `CreateSchoolsAsync` | `POST /api/v3/sc/partner/schools` |
| Удалить школу | `DeleteSchoolAsync` | `DELETE /api/v3/sc/partner/schools` |

Все методы ограничены 1 запросом в секунду.

## Быстрый старт

```csharp
using TBankNet.Junior;

// mTLS: сертификат ГОСТ настраивается на обработчике HttpClient.
var handler = new HttpClientHandler();
handler.ClientCertificates.Add(gostClientCertificate);

using var httpClient = new HttpClient(handler);

var client = new TBankJuniorClient(httpClient, new TBankJuniorClientOptions
{
    ApiToken = "YOUR_API_TOKEN"
});

var cards = await client.GetSchoolCardsAsync(
    from: DateTimeOffset.Parse("2024-09-01T00:00:00Z"),
    to: DateTimeOffset.Parse("2024-09-30T23:59:59Z"));

foreach (var card in cards.Cards)
{
    Console.WriteLine($"{card.Uid} — {card.School} {card.Class}");
}
```

## Обработка ошибок

- `TBankJuniorValidationException` — локальная валидация запроса.
- `TBankJuniorApiException` — ошибка API T-Bank (статус вне 2xx) с телом `errorCode` / `errorId` / `errorMessage`.
- `TBankJuniorTransportException` — ответ не получен (сеть, DNS, TLS, ошибка mTLS-рукопожатия).
- `TBankJuniorProtocolException` — ответ получен, но не разбирается как ожидаемая модель.

## Репозиторий

https://github.com/ai-iskuzhin/TBankNet.Junior
