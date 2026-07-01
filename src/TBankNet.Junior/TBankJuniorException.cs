namespace TBankNet.Junior;

/// <summary>
/// Базовое исключение SDK TBankNet.Junior.
/// </summary>
/// <remarks>
/// Используется для транспортных, протокольных, локальных ошибок валидации и ошибок API T-Bank.
/// </remarks>
public abstract class TBankJuniorException : Exception
{
    /// <summary>
    /// Создает исключение SDK.
    /// </summary>
    /// <param name="message">Сообщение исключения.</param>
    protected TBankJuniorException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Создает исключение SDK с внутренней причиной.
    /// </summary>
    /// <param name="message">Сообщение исключения.</param>
    /// <param name="innerException">Внутренняя причина.</param>
    protected TBankJuniorException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
