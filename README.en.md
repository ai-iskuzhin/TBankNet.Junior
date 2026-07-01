<table>
  <tr>
    <td width="170" align="center" valign="middle">
      <img src="https://raw.githubusercontent.com/ai-iskuzhin/TBankNet.Junior/main/assets/icon.png" width="140" alt="TBankNet.Junior logo" />
    </td>
    <td valign="middle">
      <h1>TBankNet.Junior</h1>
      <p>Unofficial .NET SDK for the <a href="https://developer.tbank.ru/docs/api/get-api-v-3-school-cards">T-Bank T-API "Junior"</a> (school cards) methods: list cards and manage schools.</p>
      <p>
        <a href="https://github.com/ai-iskuzhin/TBankNet.Junior/blob/main/LICENSE"><img src="https://img.shields.io/github/license/ai-iskuzhin/TBankNet.Junior?style=flat-square" alt="License" /></a>
        <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/targets-netstandard2.0%20%7C%20net8.0%20%7C%20net10.0-512BD4?logo=dotnet&amp;style=flat-square" alt="Targets" /></a>
        <a href="https://www.nuget.org/packages/TBankNet.Junior"><img src="https://img.shields.io/nuget/v/TBankNet.Junior?logo=nuget&amp;style=flat-square" alt="NuGet version" /></a>
      </p>
    </td>
  </tr>
</table>

**English** · [Русский](README.md)

> ⚠️ **A GOST mTLS certificate is required.** All "Junior" methods work only over mTLS in addition to
> the Bearer token. The certificate is configured on the `HttpClient` you pass to the client. See
> [certificates/mtls](https://developer.tbank.ru/docs/intro/manuals/certificates/mtls).

> This project is not affiliated with T-Bank and is developed independently. "T-Bank", "Junior" and related names belong to their respective owners.

## Installation

```bash
dotnet add package TBankNet.Junior
```

Targets `netstandard2.0`, `net8.0` and `net10.0`. On `net8.0`/`net10.0` the built-in `System.Text.Json` is used; on `netstandard2.0` the `System.Text.Json` and `System.Net.Http.Json` packages are pulled in.

## Supported methods

| T-API method | Client API | HTTP | RPS |
| --- | --- | --- | --- |
| List school cards | `GetSchoolCardsAsync` | `GET /api/v3/sc/school-cards` | 1 |
| List schools | `GetSchoolsAsync` | `GET /api/v3/sc/partner/schools` | 1 |
| Create schools | `CreateSchoolsAsync` | `POST /api/v3/sc/partner/schools` | 1 |
| Delete a school | `DeleteSchoolAsync` | `DELETE /api/v3/sc/partner/schools` | 1 |

Full field reference: [docs/api-junior.md](docs/api-junior.md).

## Quick start

```csharp
using TBankNet.Junior;

// mTLS: the GOST certificate is configured on the HttpClient handler.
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

### Managing schools

```csharp
var schools = await client.GetSchoolsAsync();

var created = await client.CreateSchoolsAsync(new TBankJuniorCreateSchoolsRequest
{
    Schools = new[]
    {
        new TBankJuniorSchoolToCreate { Form = "МАОУ", Type = "СОШ", Number = "1", Name = "Gorky school", City = "Ufa" }
    }
});

await client.DeleteSchoolAsync(created.Schools[0].Id);
```

## Error handling

Responses with a status outside the 2xx range raise a `TBankJuniorApiException` carrying the parsed error body:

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

| Exception | When it is thrown |
| --- | --- |
| `TBankJuniorValidationException` | Local request validation before sending. |
| `TBankJuniorApiException` | T-API response with a status outside the 2xx range. |
| `TBankJuniorTransportException` | No response received (network, DNS, TLS, mTLS handshake). |
| `TBankJuniorProtocolException` | Response received but not parseable into the expected model. |

All exceptions derive from `TBankJuniorException`.

## License

[MIT](LICENSE).
