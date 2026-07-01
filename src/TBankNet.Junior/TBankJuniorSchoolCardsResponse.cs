namespace TBankNet.Junior;

/// <summary>
/// Ответ на запрос списка школьных карт (<c>GET /api/v3/sc/school-cards</c>).
/// </summary>
public sealed record TBankJuniorSchoolCardsResponse : TBankJuniorResponse
{
    private readonly IReadOnlyList<TBankJuniorSchoolCard> cards = [];

    /// <summary>
    /// Список школьных карт.
    /// </summary>
    /// <remarks>
    /// Не более 1000 элементов. Значение <c>null</c> в ответе нормализуется в пустой список.
    /// </remarks>
    public IReadOnlyList<TBankJuniorSchoolCard> Cards
    {
        get => cards;
        init => cards = value ?? [];
    }
}
