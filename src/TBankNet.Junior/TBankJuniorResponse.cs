using System.Text.Json.Serialization;

namespace TBankNet.Junior;

/// <summary>
/// Базовый ответ T-API «Джуниор».
/// </summary>
public abstract record TBankJuniorResponse
{
    /// <summary>
    /// HTTP-метаданные ответа.
    /// </summary>
    /// <remarks>
    /// Статус, заголовки и X-Request-Id. Не входит в тело ответа T-API, заполняется клиентом.
    /// </remarks>
    [JsonIgnore]
    public TBankJuniorResponseMetadata? Metadata { get; internal set; }
}
