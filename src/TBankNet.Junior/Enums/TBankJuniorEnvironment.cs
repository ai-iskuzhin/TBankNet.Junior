namespace TBankNet.Junior;

/// <summary>
/// Среда T-API «Джуниор», в которую отправляются запросы.
/// </summary>
/// <remarks>
/// Боевая среда — GOST-хост школьных карт, требует ГОСТ mTLS-сертификат
/// (<see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>). <br/>
/// Песочница (<see cref="Sandbox"/>) работает без сертификата — только по Bearer-токену
/// <c>TBankSandboxToken</c> — и возвращает фиксированные тестовые данные.
/// </remarks>
public enum TBankJuniorEnvironment
{
    /// <summary>
    /// Боевая среда.
    /// </summary>
    /// <remarks>
    /// Соответствует <c>https://gost-openapi.tbank.ru/</c>. Требует ГОСТ mTLS-сертификат.
    /// </remarks>
    Production,

    /// <summary>
    /// Песочница T-API.
    /// </summary>
    /// <remarks>
    /// Соответствует <c>https://business.tbank.ru/openapi/sandbox/secured/</c>. <br/>
    /// mTLS-сертификат <b>не требуется</b>: для авторизации используется Bearer-токен
    /// <c>TBankSandboxToken</c> (задайте его в <see cref="TBankJuniorClientOptions.ApiToken"/>).
    /// Методы возвращают фиксированные тестовые данные, независимо от входных параметров.
    /// </remarks>
    Sandbox
}
