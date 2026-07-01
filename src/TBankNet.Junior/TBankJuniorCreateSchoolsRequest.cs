namespace TBankNet.Junior;

/// <summary>
/// Запрос на создание школ (<c>POST /api/v3/sc/partner/schools</c>).
/// </summary>
public sealed record TBankJuniorCreateSchoolsRequest
{
    /// <summary>
    /// Список школ для создания.
    /// </summary>
    /// <remarks>
    /// Не более 100 элементов.
    /// </remarks>
    public required IReadOnlyList<TBankJuniorSchoolToCreate> Schools { get; init; }
}
