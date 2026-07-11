using System.Text.Json.Serialization;

namespace TBankNet.Junior;

/// <summary>
/// Школьная карта «Джуниор» и связанная с ней информация.
/// </summary>
public sealed record TBankJuniorSchoolCard
{
    /// <summary>
    /// Дата события по карте.
    /// </summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// UID карты.
    /// </summary>
    public string? Uid { get; init; }

    /// <summary>
    /// Название школы.
    /// </summary>
    public string? School { get; init; }

    /// <summary>
    /// Класс ребёнка.
    /// </summary>
    /// <remarks>
    /// Например, «11 А». На проводе — поле <c>class</c>.
    /// </remarks>
    [JsonPropertyName("class")]
    public string? Class { get; init; }

    /// <summary>
    /// Дата рождения ребёнка.
    /// </summary>
    /// <remarks>
    /// Формат <c>yyyy-MM-dd</c>. Хранится строкой, чтобы не зависеть от <c>DateOnly</c> на netstandard2.0.
    /// </remarks>
    public string? ChildBirthDate { get; init; }

    /// <summary>
    /// Фамилия ребёнка.
    /// </summary>
    public string? ChildLastName { get; init; }

    /// <summary>
    /// Имя ребёнка.
    /// </summary>
    public string? ChildFirstName { get; init; }

    /// <summary>
    /// Отчество ребёнка.
    /// </summary>
    public string? ChildMiddleName { get; init; }

    /// <summary>
    /// Фамилия родителя.
    /// </summary>
    public string? ParentLastName { get; init; }

    /// <summary>
    /// Имя родителя.
    /// </summary>
    public string? ParentFirstName { get; init; }

    /// <summary>
    /// Отчество родителя.
    /// </summary>
    public string? ParentMiddleName { get; init; }

    /// <summary>
    /// Телефон родителя.
    /// </summary>
    public string? ParentPhone { get; init; }

    /// <summary>
    /// Идентификатор в системе партнёра.
    /// </summary>
    public string? ExternalId { get; init; }

    /// <summary>
    /// Номер карты (PAN).
    /// </summary>
    /// <remarks>
    /// ⚠️ Чувствительные данные держателя карты — скрываются в диагностических фрагментах ошибок SDK.
    /// </remarks>
    public string? Pan { get; init; }

    /// <summary>
    /// Хэш номера карты (hashed PAN).
    /// </summary>
    /// <remarks>
    /// Необратимый хэш PAN, пригоден как стабильный идентификатор карты для сверки.
    /// Скрывается в диагностических фрагментах ошибок SDK.
    /// </remarks>
    public string? Hpan { get; init; }
}
