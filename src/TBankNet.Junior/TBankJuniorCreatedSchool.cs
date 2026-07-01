namespace TBankNet.Junior;

/// <summary>
/// Созданная школа: возвращается в ответе на создание школ.
/// </summary>
public sealed record TBankJuniorCreatedSchool
{
    /// <summary>
    /// ID созданной школы.
    /// </summary>
    public long Id { get; init; }
}
