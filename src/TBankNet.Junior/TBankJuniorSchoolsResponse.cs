namespace TBankNet.Junior;

/// <summary>
/// Ответ на запрос списка школ (<c>GET /api/v3/sc/partner/schools</c>).
/// </summary>
public sealed record TBankJuniorSchoolsResponse : TBankJuniorResponse
{
    /// <summary>
    /// Список школ.
    /// </summary>
    /// <remarks>
    /// Не более 1000 элементов.
    /// </remarks>
    public IReadOnlyList<TBankJuniorSchool> Schools { get; init; } = [];
}
