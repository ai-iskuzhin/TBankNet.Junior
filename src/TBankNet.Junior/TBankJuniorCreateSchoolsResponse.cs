namespace TBankNet.Junior;

/// <summary>
/// Ответ на создание школ (<c>POST /api/v3/sc/partner/schools</c>).
/// </summary>
public sealed record TBankJuniorCreateSchoolsResponse : TBankJuniorResponse
{
    private readonly IReadOnlyList<TBankJuniorCreatedSchool> schools = [];

    /// <summary>
    /// Список созданных школ.
    /// </summary>
    /// <remarks>
    /// Не более 100 элементов. Значение <c>null</c> в ответе нормализуется в пустой список.
    /// </remarks>
    public IReadOnlyList<TBankJuniorCreatedSchool> Schools
    {
        get => schools;
        init => schools = value ?? [];
    }
}
