using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace TBankNet.Junior;

/// <summary>
/// Клиент T-API T-Bank для методов «Джуниор» (школьные карты).
/// </summary>
/// <remarks>
/// ⚠️ Все методы требуют ГОСТ mTLS-сертификат в дополнение к Bearer-токену. Сертификат настраивается
/// на обработчике переданного <see cref="HttpClient"/> (например, <c>HttpClientHandler.ClientCertificates</c>).
/// См. <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>. <br/>
/// Для каждого запроса генерируется заголовок <c>X-Request-Id</c> (его можно задать явно).
/// Ответы со статусом вне диапазона 2xx приводят к <see cref="TBankJuniorApiException"/>.
/// </remarks>
public sealed class TBankJuniorClient
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();
    private static readonly string UserAgent = BuildUserAgent();

    private readonly HttpClient httpClient;
    private readonly TBankJuniorClientOptions options;

    /// <summary>
    /// Создает клиент «Джуниор».
    /// </summary>
    /// <param name="httpClient">HTTP-клиент, настроенный на mTLS с ГОСТ-сертификатом. Может управляться <c>IHttpClientFactory</c>.</param>
    /// <param name="options">Настройки клиента.</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="httpClient"/> или <paramref name="options"/> равны null.</exception>
    /// <exception cref="ArgumentException">Если не задан <see cref="TBankJuniorClientOptions.ApiToken"/>.</exception>
    public TBankJuniorClient(HttpClient httpClient, TBankJuniorClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ApiToken))
        {
            throw new ArgumentException("API token must be configured.", nameof(options));
        }

        this.httpClient = httpClient;
        this.options = options;
    }

    /// <summary>
    /// Возвращает список школьных карт «Джуниор» за указанный период.
    /// </summary>
    /// <remarks>
    /// Метод <c>GET /api/v3/sc/school-cards</c>. Ограничение — 1 запрос в секунду. <br/>
    /// ⚠️ Требуется ГОСТ mTLS-сертификат:
    /// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
    /// </remarks>
    /// <param name="from">Дата начала периода по UTC, включительно.</param>
    /// <param name="to">Дата окончания периода по UTC, включительно.</param>
    /// <param name="requestId">Значение заголовка <c>X-Request-Id</c>. Если null, генерируется автоматически.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список школьных карт.</returns>
    public Task<TBankJuniorSchoolCardsResponse> GetSchoolCardsAsync(
        DateTimeOffset from,
        DateTimeOffset to,
        string? requestId = null,
        CancellationToken cancellationToken = default)
    {
        TBankJuniorRequestValidator.ValidatePeriod(from, to);

        var path = $"api/v3/sc/school-cards?from={Uri.EscapeDataString(FormatDate(from))}&to={Uri.EscapeDataString(FormatDate(to))}";

        return SendAsync<TBankJuniorSchoolCardsResponse>(HttpMethod.Get, path, body: null, requestId, cancellationToken);
    }

    /// <summary>
    /// Возвращает список школ, к которым можно привязать карты «Джуниор».
    /// </summary>
    /// <remarks>
    /// Метод <c>GET /api/v3/sc/partner/schools</c>. Ограничение — 1 запрос в секунду. <br/>
    /// ⚠️ Требуется ГОСТ mTLS-сертификат:
    /// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
    /// </remarks>
    /// <param name="requestId">Значение заголовка <c>X-Request-Id</c>. Если null, генерируется автоматически.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список школ.</returns>
    public Task<TBankJuniorSchoolsResponse> GetSchoolsAsync(
        string? requestId = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<TBankJuniorSchoolsResponse>(
            HttpMethod.Get, "api/v3/sc/partner/schools", body: null, requestId, cancellationToken);
    }

    /// <summary>
    /// Создает школы, к которым можно привязать карты «Джуниор».
    /// </summary>
    /// <remarks>
    /// Метод <c>POST /api/v3/sc/partner/schools</c>. Ограничение — 1 запрос в секунду. <br/>
    /// ⚠️ Требуется ГОСТ mTLS-сертификат:
    /// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
    /// </remarks>
    /// <param name="request">Список школ для создания (не более 100).</param>
    /// <param name="requestId">Значение заголовка <c>X-Request-Id</c>. Если null, генерируется автоматически.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список созданных школ с их ID.</returns>
    public Task<TBankJuniorCreateSchoolsResponse> CreateSchoolsAsync(
        TBankJuniorCreateSchoolsRequest request,
        string? requestId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        TBankJuniorRequestValidator.ValidateCreateSchools(request);

        return SendAsync<TBankJuniorCreateSchoolsResponse>(
            HttpMethod.Post, "api/v3/sc/partner/schools", request, requestId, cancellationToken);
    }

    /// <summary>
    /// Удаляет школу из проекта школьных карт.
    /// </summary>
    /// <remarks>
    /// Метод <c>DELETE /api/v3/sc/partner/schools</c>. Ограничение — 1 запрос в секунду. <br/>
    /// ⚠️ Требуется ГОСТ mTLS-сертификат:
    /// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
    /// </remarks>
    /// <param name="id">ID школы.</param>
    /// <param name="requestId">Значение заголовка <c>X-Request-Id</c>. Если null, генерируется автоматически.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Метаданные ответа (статус, X-Request-Id).</returns>
    public Task<TBankJuniorResponseMetadata> DeleteSchoolAsync(
        long id,
        string? requestId = null,
        CancellationToken cancellationToken = default)
    {
        var path = $"api/v3/sc/partner/schools?id={id.ToString(CultureInfo.InvariantCulture)}";

        return SendNoContentAsync(HttpMethod.Delete, path, requestId, cancellationToken);
    }

    private async Task<TResponse> SendAsync<TResponse>(
        HttpMethod method,
        string relativePath,
        object? body,
        string? requestId,
        CancellationToken cancellationToken)
        where TResponse : TBankJuniorResponse
    {
        using var response = await ExecuteAsync(method, relativePath, body, requestId, cancellationToken)
            .ConfigureAwait(false);

        var (responseBody, responseRequestId) = await ReadAsync(response, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw CreateApiException(method, relativePath, response.StatusCode, responseRequestId, responseBody);
        }

        var result = DeserializeBody<TResponse>(method, relativePath, response.StatusCode, responseRequestId, responseBody);
        result.Metadata = CreateResponseMetadata(response, responseRequestId, responseBody, options.CaptureRawResponseBody);

        return result;
    }

    private async Task<TBankJuniorResponseMetadata> SendNoContentAsync(
        HttpMethod method,
        string relativePath,
        string? requestId,
        CancellationToken cancellationToken)
    {
        using var response = await ExecuteAsync(method, relativePath, body: null, requestId, cancellationToken)
            .ConfigureAwait(false);

        var (responseBody, responseRequestId) = await ReadAsync(response, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw CreateApiException(method, relativePath, response.StatusCode, responseRequestId, responseBody);
        }

        return CreateResponseMetadata(response, responseRequestId, responseBody, options.CaptureRawResponseBody);
    }

    private async Task<HttpResponseMessage> ExecuteAsync(
        HttpMethod method,
        string relativePath,
        object? body,
        string? requestId,
        CancellationToken cancellationToken)
    {
        var endpoint = new Uri(options.ResolveBaseAddress(), relativePath);
        var effectiveRequestId = string.IsNullOrWhiteSpace(requestId) ? Guid.NewGuid().ToString() : requestId!;

        try
        {
            using var httpRequest = new HttpRequestMessage(method, endpoint);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiToken);
            httpRequest.Headers.TryAddWithoutValidation("X-Request-Id", effectiveRequestId);
            httpRequest.Headers.UserAgent.ParseAdd(UserAgent);
            httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (body is not null)
            {
                httpRequest.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);
            }

            return await httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            throw new TBankJuniorTransportException(
                $"T-Bank {method} {relativePath} request failed before a response was received. " +
                "Verify the GOST mTLS certificate and network connectivity.",
                exception);
        }
    }

    private static async Task<(string Body, string? RequestId)> ReadAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
#if NETSTANDARD2_0
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#else
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#endif
        string? requestId = null;
        if (response.Headers.TryGetValues("X-Request-Id", out var values))
        {
            requestId = values.FirstOrDefault();
        }

        return (body, requestId);
    }

    private static TBankJuniorApiException CreateApiException(
        HttpMethod method,
        string relativePath,
        System.Net.HttpStatusCode statusCode,
        string? requestId,
        string responseBody)
    {
        TBankJuniorError? error = null;
        if (!string.IsNullOrWhiteSpace(responseBody))
        {
            try
            {
                error = JsonSerializer.Deserialize<TBankJuniorError>(responseBody, JsonOptions);
            }
            catch (JsonException)
            {
                // Тело ошибки не соответствует ожидаемой схеме — оставляем error = null.
            }
        }

        var suffix = error?.ErrorCode is { Length: > 0 } code ? $" ErrorCode '{code}'." : ".";

        return new TBankJuniorApiException(
            $"T-Bank {method} {relativePath} returned HTTP {(int)statusCode} ({statusCode}){suffix}",
            statusCode,
            error,
            requestId);
    }

    private static TResponse DeserializeBody<TResponse>(
        HttpMethod method,
        string relativePath,
        System.Net.HttpStatusCode statusCode,
        string? requestId,
        string responseBody)
        where TResponse : TBankJuniorResponse
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            throw new TBankJuniorProtocolException(
                $"T-Bank {method} {relativePath} response body was empty. HTTP {(int)statusCode} ({statusCode}).",
                statusCode,
                requestId);
        }

        try
        {
            return JsonSerializer.Deserialize<TResponse>(responseBody, JsonOptions)
                ?? throw new TBankJuniorProtocolException(
                    $"T-Bank {method} {relativePath} response body was null after deserialization.",
                    statusCode,
                    requestId,
                    CreateBodyPreview(responseBody));
        }
        catch (JsonException exception)
        {
            var preview = CreateBodyPreview(responseBody);
            throw new TBankJuniorProtocolException(
                $"T-Bank {method} {relativePath} response body was not valid JSON for the expected model. HTTP {(int)statusCode} ({statusCode}). " +
                "If the response looks valid, this SDK version's model may be out of date — please report it: https://github.com/ai-iskuzhin/TBankNet.Junior/issues/new. " +
                $"Response preview: {preview}",
                statusCode,
                requestId,
                preview,
                exception);
        }
    }

    private static TBankJuniorResponseMetadata CreateResponseMetadata(
        HttpResponseMessage response,
        string? requestId,
        string responseBody,
        bool captureRawResponseBody)
    {
        var headers = response.Headers
            .Concat(response.Content.Headers)
            .GroupBy(static header => header.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                static group => group.Key,
                static group => group.SelectMany(static header => header.Value).ToArray(),
                StringComparer.OrdinalIgnoreCase);

        return new TBankJuniorResponseMetadata(
            response.StatusCode,
            requestId,
            headers,
            captureRawResponseBody ? responseBody : null);
    }

    private static string FormatDate(DateTimeOffset value)
    {
        return value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss'Z'", CultureInfo.InvariantCulture);
    }

    private static string CreateBodyPreview(string responseBody)
    {
        var preview = RedactSensitiveFields(responseBody);
        const int maxLength = 512;

        return preview.Length <= maxLength ? preview : preview.Substring(0, maxLength);
    }

    private static string RedactSensitiveFields(string value)
    {
        // Скрываем персональные данные детей и родителей, а также данные карты (PAN/hashed PAN)
        // из диагностических фрагментов.
        return Regex.Replace(
            value,
            "(\"(?:childFirstName|childLastName|childMiddleName|childBirthDate|parentFirstName|parentLastName|parentMiddleName|parentPhone|pan|hpan)\"\\s*:\\s*\")([^\"]*)(\")",
            "$1***REDACTED***$3",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static string BuildUserAgent()
    {
        var assembly = typeof(TBankJuniorClient).Assembly;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? assembly.GetName().Version?.ToString()
            ?? "0.0.0";

        var metadataSeparator = version.IndexOf('+');
        if (metadataSeparator >= 0)
        {
            version = version.Substring(0, metadataSeparator);
        }

        return $"TBankNet.Junior/{version} ({RuntimeInformation.FrameworkDescription})";
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        // Web-дефолты дают camelCase (childFirstName, externalId, ...), как ожидает T-API.
        // Relaxed encoder не экранирует кириллицу (\uXXXX) — тело читаемо и компактно для русских данных.
        return new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }
}
