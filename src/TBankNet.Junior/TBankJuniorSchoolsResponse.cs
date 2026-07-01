namespace TBankNet.Junior;

/// <summary>
/// Ответ на запрос списка школ (<c>GET /api/v3/sc/partner/schools</c>).
/// </summary>
public sealed record TBankJuniorSchoolsResponse : TBankJuniorResponse
{
    private readonly IReadOnlyList<TBankJuniorSchool> schools = [];

    /// <summary>
    /// Список школ.
    /// </summary>
    /// <remarks>
    /// Не более 1000 элементов. Значение <c>null</c> в ответе нормализуется в пустой список.
    /// </remarks>
    public IReadOnlyList<TBankJuniorSchool> Schools
    {
        get => schools;
        init => schools = value ?? [];
    }
}
