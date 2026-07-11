namespace TBankNet.Junior;

/// <summary>
/// Настройки клиента T-API «Джуниор» (школьные карты).
/// </summary>
/// <remarks>
/// ⚠️ Все методы требуют ГОСТ mTLS-сертификат в дополнение к Bearer-токену. Сертификат настраивается
/// на <see cref="System.Net.Http.HttpClient"/> (на его обработчике), который передаётся в
/// <see cref="TBankJuniorClient"/>. См.
/// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
/// </remarks>
/// <example>
/// <code>
/// var handler = new HttpClientHandler();
/// handler.ClientCertificates.Add(gostClientCertificate);
///
/// var client = new TBankJuniorClient(new HttpClient(handler), new TBankJuniorClientOptions
/// {
///     ApiToken = "YOUR_API_TOKEN"
/// });
/// </code>
/// </example>
public sealed class TBankJuniorClientOptions
{
    /// <summary>
    /// API-токен T-Bank для авторизации по схеме Bearer.
    /// </summary>
    /// <remarks>
    /// Отправляется в заголовке <c>Authorization: Bearer &lt;token&gt;</c>. Не заменяет mTLS-сертификат.
    /// </remarks>
    public required string ApiToken { get; init; }

    /// <summary>
    /// Среда T-API, используемая при отсутствии <see cref="BaseAddress"/>.
    /// </summary>
    /// <remarks>
    /// По умолчанию <see cref="TBankJuniorEnvironment.Production"/>.
    /// </remarks>
    public TBankJuniorEnvironment Environment { get; init; } = TBankJuniorEnvironment.Production;

    /// <summary>
    /// Явный базовый адрес T-API, если нужно переопределить среду.
    /// </summary>
    /// <remarks>
    /// Например, <c>https://gost-openapi.tbank.ru/</c>. <br/>
    /// Может не заканчиваться на «/» — клиент нормализует адрес.
    /// </remarks>
    public Uri? BaseAddress { get; init; }

    /// <summary>
    /// Сохранять сырое тело ответа в <see cref="TBankJuniorResponseMetadata.RawResponseBody"/>.
    /// </summary>
    /// <remarks>
    /// false по умолчанию, чтобы случайно не хранить персональные данные детей и родителей.
    /// </remarks>
    public bool CaptureRawResponseBody { get; init; }

    internal Uri ResolveBaseAddress()
    {
        if (BaseAddress is not null)
        {
            return BaseAddress.AbsoluteUri.EndsWith("/", StringComparison.Ordinal)
                ? BaseAddress
                : new Uri(BaseAddress.AbsoluteUri + "/");
        }

        return Environment switch
        {
            TBankJuniorEnvironment.Production => new Uri("https://gost-openapi.tbank.ru/"),
            TBankJuniorEnvironment.Sandbox => new Uri("https://business.tbank.ru/openapi/sandbox/secured/"),
            _ => throw new InvalidOperationException($"Unsupported Junior environment: {Environment}.")
        };
    }
}
