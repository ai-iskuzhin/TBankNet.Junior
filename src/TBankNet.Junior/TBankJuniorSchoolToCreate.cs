namespace TBankNet.Junior;

/// <summary>
/// Данные школы для создания.
/// </summary>
/// <remarks>
/// Точная схема тела создания в документации приведена как <c>{ ... }</c>; поля выведены из модели
/// школы в ответе (<see cref="TBankJuniorSchool"/>) без <c>id</c>, <c>created</c> и <c>updated</c>.
/// Уточните состав полей в актуальной документации при необходимости.
/// </remarks>
public sealed record TBankJuniorSchoolToCreate
{
    /// <summary>
    /// Организационно-правовая форма.
    /// </summary>
    /// <remarks>
    /// Например, «МАОУ».
    /// </remarks>
    public string? Form { get; init; }

    /// <summary>
    /// Тип образовательного учреждения.
    /// </summary>
    /// <remarks>
    /// Например, «СОШ».
    /// </remarks>
    public string? Type { get; init; }

    /// <summary>
    /// Номер школы.
    /// </summary>
    public string? Number { get; init; }

    /// <summary>
    /// Название школы.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Город.
    /// </summary>
    public string? City { get; init; }

    /// <summary>
    /// Идентификатор в системе партнёра.
    /// </summary>
    public string? ExternalId { get; init; }
}
