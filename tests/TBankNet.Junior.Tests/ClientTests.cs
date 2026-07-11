using System.Net;

namespace TBankNet.Junior.Tests;

public sealed class ClientTests
{
    private static TBankJuniorClient CreateClient(StubHttpMessageHandler handler)
    {
        var options = new TBankJuniorClientOptions { ApiToken = "secret-token" };
        return new TBankJuniorClient(new HttpClient(handler), options);
    }

    [Fact]
    public async Task Sandbox_environment_targets_secured_sandbox_host()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{ "schools": [] }""");
        var options = new TBankJuniorClientOptions
        {
            ApiToken = "TBankSandboxToken",
            Environment = TBankJuniorEnvironment.Sandbox,
        };
        var client = new TBankJuniorClient(new HttpClient(handler), options);

        await client.GetSchoolsAsync();

        Assert.Equal(
            "https://business.tbank.ru/openapi/sandbox/secured/api/v3/sc/partner/schools",
            handler.LastRequest!.RequestUri!.AbsoluteUri);
        Assert.Equal("TBankSandboxToken", handler.LastRequest.Headers.Authorization!.Parameter);
    }

    [Fact]
    public async Task GetSchoolCards_builds_query_and_sends_bearer_auth()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{ "cards": [] }""");
        var client = CreateClient(handler);

        var response = await client.GetSchoolCardsAsync(
            from: new DateTimeOffset(2022, 2, 1, 21, 0, 0, TimeSpan.Zero),
            to: new DateTimeOffset(2022, 2, 2, 21, 0, 0, TimeSpan.Zero));

        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal(
            "https://gost-openapi.tbank.ru/api/v3/sc/school-cards?from=2022-02-01T21%3A00%3A00Z&to=2022-02-02T21%3A00%3A00Z",
            handler.LastRequest.RequestUri!.AbsoluteUri);
        Assert.Equal("Bearer", handler.LastRequest.Headers.Authorization!.Scheme);
        Assert.Equal("secret-token", handler.LastRequest.Headers.Authorization.Parameter);
        Assert.True(handler.LastRequest.Headers.Contains("X-Request-Id"));
        Assert.Empty(response.Cards);
        Assert.Equal(HttpStatusCode.OK, response.Metadata!.HttpStatusCode);
    }

    [Fact]
    public async Task CreateSchools_posts_body()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{ "schools": [ { "id": 7 } ] }""");
        var client = CreateClient(handler);

        var response = await client.CreateSchoolsAsync(new TBankJuniorCreateSchoolsRequest
        {
            Schools = new[] { new TBankJuniorSchoolToCreate { Name = "Школа" } },
        });

        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("https://gost-openapi.tbank.ru/api/v3/sc/partner/schools", handler.LastRequest.RequestUri!.AbsoluteUri);
        Assert.Contains("\"name\":\"Школа\"", handler.LastRequestBody);
        Assert.Equal(7, Assert.Single(response.Schools).Id);
    }

    [Fact]
    public async Task DeleteSchool_builds_id_query()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, "{}");
        var client = CreateClient(handler);

        var metadata = await client.DeleteSchoolAsync(42);

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
        Assert.Equal("https://gost-openapi.tbank.ru/api/v3/sc/partner/schools?id=42", handler.LastRequest.RequestUri!.AbsoluteUri);
        Assert.Equal(HttpStatusCode.OK, metadata.HttpStatusCode);
    }

    [Fact]
    public async Task Error_status_throws_api_exception_with_parsed_body()
    {
        const string errorBody = """
        { "errorCode": "SCHOOL_NOT_FOUND", "errorId": "abc-1", "errorMessage": "school does not exist" }
        """;
        var handler = new StubHttpMessageHandler(HttpStatusCode.UnprocessableEntity, errorBody);
        var client = CreateClient(handler);

        var exception = await Assert.ThrowsAsync<TBankJuniorApiException>(() => client.DeleteSchoolAsync(1));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, exception.HttpStatusCode);
        Assert.Equal("SCHOOL_NOT_FOUND", exception.ErrorCode);
        Assert.Equal("school does not exist", exception.Error!.ErrorMessage);
    }

    [Fact]
    public async Task GetSchoolCards_rejects_inverted_period()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{ "cards": [] }""");
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<TBankJuniorValidationException>(() => client.GetSchoolCardsAsync(
            from: new DateTimeOffset(2024, 2, 2, 0, 0, 0, TimeSpan.Zero),
            to: new DateTimeOffset(2024, 2, 1, 0, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public async Task Protocol_error_preview_redacts_pan_and_hpan()
    {
        // Валидный 2xx, но тело не разбирается в модель (cards — не массив) → протокольная ошибка с превью.
        const string body = """
        { "cards": "boom", "pan": "4444444444446666", "hpan": "07b38fdf1dd1dc4b16b90cc0ab4260d0c41676d5176b10515d1ca53388f3c512" }
        """;
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, body);
        var client = CreateClient(handler);

        var exception = await Assert.ThrowsAsync<TBankJuniorProtocolException>(() => client.GetSchoolCardsAsync(
            from: new DateTimeOffset(2024, 2, 1, 0, 0, 0, TimeSpan.Zero),
            to: new DateTimeOffset(2024, 2, 2, 0, 0, 0, TimeSpan.Zero)));

        Assert.NotNull(exception.ResponseBodyPreview);
        Assert.DoesNotContain("4444444444446666", exception.ResponseBodyPreview);
        Assert.DoesNotContain("07b38fdf1dd1dc4b16b90cc0ab4260d0c41676d5176b10515d1ca53388f3c512", exception.ResponseBodyPreview);
        Assert.Contains("***REDACTED***", exception.ResponseBodyPreview);
    }

    [Fact]
    public async Task CreateSchools_rejects_empty_list()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{ "schools": [] }""");
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<TBankJuniorValidationException>(() => client.CreateSchoolsAsync(
            new TBankJuniorCreateSchoolsRequest { Schools = Array.Empty<TBankJuniorSchoolToCreate>() }));
    }
}
