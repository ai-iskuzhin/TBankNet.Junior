namespace TBankNet.Junior;

/// <summary>
/// Школа, к которой можно привязать карты «Джуниор».
/// </summary>
public sealed record TBankJuniorSchool
{
    /// <summary>
    /// ID школы в системе T-Bank.
    /// </summary>
    public long Id { get; init; }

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

    /// <summary>
    /// Дата создания записи.
    /// </summary>
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// Дата обновления записи.
    /// </summary>
    public DateTimeOffset? Updated { get; init; }
}
