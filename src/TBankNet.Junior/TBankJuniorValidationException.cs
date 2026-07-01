namespace TBankNet.Junior;

/// <summary>
/// Ошибка локальной валидации запроса до отправки в T-API.
/// </summary>
/// <remarks>
/// Используется для очевидно некорректных запросов: пустой список школ, неверный период дат.
/// </remarks>
public sealed class TBankJuniorValidationException : TBankJuniorException
{
    /// <summary>
    /// Создает исключение локальной валидации.
    /// </summary>
    /// <param name="message">Описание ошибки валидации.</param>
    public TBankJuniorValidationException(string message)
        : base(message)
    {
    }
}
