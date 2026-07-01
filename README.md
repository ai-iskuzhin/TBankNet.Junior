<table>
  <tr>
    <td width="170" align="center" valign="middle">
      <img src="https://raw.githubusercontent.com/ai-iskuzhin/TBankNet.Junior/main/assets/icon.png" width="140" alt="Логотип TBankNet.Junior" />
    </td>
    <td valign="middle">
      <h1>TBankNet.Junior</h1>
      <p>Неофициальный .NET SDK для методов <a href="https://developer.tbank.ru/docs/api/get-api-v-3-school-cards">T-API T-Bank «Джуниор»</a> (школьные карты): список карт и управление школами.</p>
      <p>
        <a href="https://github.com/ai-iskuzhin/TBankNet.Junior/blob/main/LICENSE"><img src="https://img.shields.io/github/license/ai-iskuzhin/TBankNet.Junior?style=flat-square" alt="License" /></a>
        <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/targets-netstandard2.0%20%7C%20net8.0%20%7C%20net10.0-512BD4?logo=dotnet&amp;style=flat-square" alt="Targets" /></a>
        <a href="https://www.nuget.org/packages/TBankNet.Junior"><img src="https://img.shields.io/nuget/v/TBankNet.Junior?logo=nuget&amp;style=flat-square" alt="Версия NuGet" /></a>
      </p>
    </td>
  </tr>
</table>

[English](README.en.md) · **Русский**

> ⚠️ **Требуется ГОСТ mTLS-сертификат.** Все методы «Джуниор» работают только по mTLS в дополнение к
> Bearer-токену. Сертификат настраивается на `HttpClient`, который вы передаёте клиенту. См.
> [certificates/mtls](https://developer.tbank.ru/docs/intro/manuals/certificates/mtls).

> Проект не аффилирован с T-Bank и разрабатывается независимо. «T-Bank», «Джуниор» и связанные названия принадлежат их правообладателям.

## Установка

```bash
dotnet add package TBankNet.Junior
```

Поддерживаются `netstandard2.0`, `net8.0` и `net10.0`. На `net8.0`/`net10.0` используется встроенный `System.Text.Json`; на `netstandard2.0` подтягиваются `System.Text.Json` и `System.Net.Http.Json`.

## Поддерживаемые методы

| Метод T-API | API клиента | HTTP | RPS |
| --- | --- | --- | --- |
| Получить список школьных карт | `GetSchoolCardsAsync` | `GET /api/v3/sc/school-cards` | 1 |
| Получить список школ | `GetSchoolsAsync` | `GET /api/v3/sc/partner/schools` | 1 |
| Создать школы | `CreateSchoolsAsync` | `POST /api/v3/sc/partner/schools` | 1 |
| Удалить школу | `DeleteSchoolAsync` | `DELETE /api/v3/sc/partner/schools` | 1 |

Полное описание полей — в [docs/api-junior.md](docs/api-junior.md).

## Быстрый старт

```csharp
using TBankNet.Junior;

// mTLS: ГОСТ-сертификат настраивается на обработчике HttpClient.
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

### Управление школами

```csharp
var schools = await client.GetSchoolsAsync();

var created = await client.CreateSchoolsAsync(new TBankJuniorCreateSchoolsRequest
{
    Schools = new[]
    {
        new TBankJuniorSchoolToCreate { Form = "МАОУ", Type = "СОШ", Number = "1", Name = "им. А. М. Горького", City = "Уфа" }
    }
});

await client.DeleteSchoolAsync(created.Schools[0].Id);
```

## Обработка ошибок

Ответы со статусом вне диапазона 2xx приводят к `TBankJuniorApiException` с разобранным телом ошибки:

```csharp
try
{
    var schools = await client.GetSchoolsAsync();
}
catch (TBankJuniorApiException ex)
{
    Console.WriteLine($"HTTP {(int)ex.HttpStatusCode}: {ex.ErrorCode} — {ex.Error?.ErrorMessage}");
}
```

| Исключение | Когда возникает |
| --- | --- |
| `TBankJuniorValidationException` | Локальная валидация запроса до отправки. |
| `TBankJuniorApiException` | Ответ T-API со статусом вне диапазона 2xx. |
| `TBankJuniorTransportException` | Ответ не получен (сеть, DNS, TLS, ошибка mTLS). |
| `TBankJuniorProtocolException` | Ответ получен, но не разбирается как ожидаемая модель. |

Все исключения наследуются от `TBankJuniorException`.

## Лицензия

[MIT](LICENSE).
