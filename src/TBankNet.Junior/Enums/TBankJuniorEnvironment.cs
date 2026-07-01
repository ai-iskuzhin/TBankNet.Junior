namespace TBankNet.Junior;

/// <summary>
/// Среда T-API «Джуниор», в которую отправляются запросы.
/// </summary>
/// <remarks>
/// GOST-хост школьных карт. Отдельный адрес песочницы в предоставленной документации не приведён —
/// для песочницы задайте <see cref="TBankJuniorClientOptions.BaseAddress"/> явно. <br/>
/// ⚠️ Все методы требуют ГОСТ mTLS-сертификат:
/// <see href="https://developer.tbank.ru/docs/intro/manuals/certificates/mtls">certificates/mtls</see>.
/// </remarks>
public enum TBankJuniorEnvironment
{
    /// <summary>
    /// Боевая среда.
    /// </summary>
    /// <remarks>
    /// Соответствует <c>https://gost-openapi.tbank.ru/</c>.
    /// </remarks>
    Production
}
