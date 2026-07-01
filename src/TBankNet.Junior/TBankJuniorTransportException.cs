namespace TBankNet.Junior;

/// <summary>
/// Ошибка транспорта: запрос не получил корректный HTTP-ответ.
/// </summary>
/// <remarks>
/// Например, DNS, TLS, ошибка mTLS-рукопожатия, сетевой сбой или ошибка HttpClient до получения ответа.
/// </remarks>
public sealed class TBankJuniorTransportException : TBankJuniorException
{
    /// <summary>
    /// Создает исключение транспортного уровня.
    /// </summary>
    /// <param name="message">Сообщение исключения.</param>
    /// <param name="innerException">Исходная ошибка транспорта.</param>
    public TBankJuniorTransportException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
