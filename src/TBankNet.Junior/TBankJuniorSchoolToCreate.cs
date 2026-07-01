namespace TBankNet.Junior;

/// <summary>
/// Данные школы для создания.
/// </summary>
/// <remarks>
/// Поля: <c>form</c>, <c>type</c>, <c>number</c>, <c>name</c>, <c>city</c>, <c>externalId</c> —
/// модель школы (<see cref="TBankJuniorSchool"/>) без <c>id</c>, <c>created</c> и <c>updated</c>.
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
