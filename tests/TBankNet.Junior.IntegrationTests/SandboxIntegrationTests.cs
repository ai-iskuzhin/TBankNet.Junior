using System.Globalization;
using System.Net;

// Песочница ограничена 1 RPS на метод — гоняем тесты последовательно, без параллелизма.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace TBankNet.Junior.IntegrationTests;

/// <summary>
/// Интеграционные тесты SDK против реальной песочницы T-API «Джуниор»
/// (<c>https://business.tbank.ru/openapi/sandbox/secured/</c>).
/// </summary>
/// <remarks>
/// Проверяют, что клиент действительно достучится до песочницы по всем четырём методам —
/// без mTLS-сертификата, только с Bearer-токеном <c>TBankSandboxToken</c>. По умолчанию
/// пропускаются; включаются переменной окружения <c>TBANK_JUNIOR_SANDBOX_TESTS=1</c>.
/// </remarks>
[Trait("Category", "Integration")]
public sealed class SandboxIntegrationTests
{
    private static TBankJuniorClient CreateClient()
    {
        // Песочнице не нужен ГОСТ-сертификат — берём обычный HttpClient без обработчика mTLS.
        var httpClient = new HttpClient();
        var options = new TBankJuniorClientOptions
        {
            ApiToken = SandboxSettings.Token,
            Environment = TBankJuniorEnvironment.Sandbox,
            CaptureRawResponseBody = true,
        };

        return new TBankJuniorClient(httpClient, options);
    }

    [SandboxFact]
    public async Task GetSchools_returns_ok_with_seeded_school()
    {
        var client = CreateClient();

        var response = await client.GetSchoolsAsync();

        Assert.Equal(HttpStatusCode.OK, response.Metadata!.HttpStatusCode);
        Assert.NotEmpty(response.Schools);

        var school = response.Schools[0];
        Assert.True(school.Id > 0);
        Assert.False(string.IsNullOrWhiteSpace(school.Name));
    }

    [SandboxFact]
    public async Task GetSchoolCards_returns_ok_with_seeded_card()
    {
        var client = CreateClient();

        var response = await client.GetSchoolCardsAsync(
            from: DateTimeOffset.Parse("2024-09-01T00:00:00Z", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal),
            to: DateTimeOffset.Parse("2024-09-30T23:59:59Z", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal));

        Assert.Equal(HttpStatusCode.OK, response.Metadata!.HttpStatusCode);
        Assert.NotEmpty(response.Cards);

        var card = response.Cards[0];
        Assert.False(string.IsNullOrWhiteSpace(card.Uid));
        Assert.False(string.IsNullOrWhiteSpace(card.School));
        // Песочница отдаёт данные карты — проверяем, что они десериализуются.
        Assert.False(string.IsNullOrWhiteSpace(card.Pan));
        Assert.False(string.IsNullOrWhiteSpace(card.Hpan));
    }

    [SandboxFact]
    public async Task CreateSchools_returns_ok_with_ids()
    {
        var client = CreateClient();

        var response = await client.CreateSchoolsAsync(new TBankJuniorCreateSchoolsRequest
        {
            Schools = new[]
            {
                new TBankJuniorSchoolToCreate
                {
                    Form = "МАОУ",
                    Type = "СОШ",
                    Number = "1",
                    Name = "им. А. М. Горького",
                    City = "Уфа",
                    ExternalId = "sdk-integration",
                },
            },
        });

        Assert.Equal(HttpStatusCode.OK, response.Metadata!.HttpStatusCode);
        Assert.NotEmpty(response.Schools);
        Assert.True(response.Schools[0].Id > 0);
    }

    [SandboxFact]
    public async Task DeleteSchool_returns_ok()
    {
        var client = CreateClient();

        var metadata = await client.DeleteSchoolAsync(id: 1);

        Assert.Equal(HttpStatusCode.OK, metadata.HttpStatusCode);
    }

    [SandboxFact]
    public async Task Response_echoes_client_supplied_x_request_id()
    {
        var client = CreateClient();
        var requestId = "sdk-it-" + Guid.NewGuid().ToString("N");

        var response = await client.GetSchoolsAsync(requestId: requestId);

        // Песочница возвращает тот же X-Request-Id, что и в запросе — он оседает в метаданных.
        Assert.Equal(requestId, response.Metadata!.RequestId);
        Assert.True(
            response.Metadata.Headers.ContainsKey("X-Request-Id"),
            "Response is expected to carry an X-Request-Id tracing header.");
    }

    [SandboxFact]
    public async Task Response_carries_server_generated_x_request_id_when_none_supplied()
    {
        var client = CreateClient();

        var response = await client.GetSchoolsAsync();

        // Даже без явного X-Request-Id сервер проставляет свой сквозной идентификатор.
        Assert.False(string.IsNullOrWhiteSpace(response.Metadata!.RequestId));
    }

    [SandboxFact]
    public async Task School_lifecycle_create_then_list_then_delete()
    {
        var client = CreateClient();

        var created = await client.CreateSchoolsAsync(new TBankJuniorCreateSchoolsRequest
        {
            Schools = new[]
            {
                new TBankJuniorSchoolToCreate
                {
                    Form = "МАОУ",
                    Type = "СОШ",
                    Number = "1",
                    Name = "им. А. М. Горького",
                    City = "Уфа",
                    ExternalId = "sdk-lifecycle",
                },
            },
        });
        var createdId = Assert.Single(created.Schools).Id;
        Assert.True(createdId > 0);

        var listed = await client.GetSchoolsAsync();
        Assert.NotEmpty(listed.Schools);

        var deleted = await client.DeleteSchoolAsync(createdId);
        Assert.Equal(HttpStatusCode.OK, deleted.HttpStatusCode);
    }
}
