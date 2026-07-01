namespace TBankNet.Junior;

/// <summary>
/// Ответ на запрос списка школьных карт (<c>GET /api/v3/sc/school-cards</c>).
/// </summary>
public sealed record TBankJuniorSchoolCardsResponse : TBankJuniorResponse
{
    /// <summary>
    /// Список школьных карт.
    /// </summary>
    /// <remarks>
    /// Не более 1000 элементов.
    /// </remarks>
    public IReadOnlyList<TBankJuniorSchoolCard> Cards { get; init; } = [];
}
