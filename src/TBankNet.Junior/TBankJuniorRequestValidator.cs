namespace TBankNet.Junior;

/// <summary>
/// Консервативная локальная валидация запросов до отправки в T-API.
/// </summary>
/// <remarks>
/// Проверяет только очевидные ограничения из документации, чтобы поймать ошибки раньше сервера.
/// </remarks>
internal static class TBankJuniorRequestValidator
{
    private const int MaxSchoolsPerRequest = 100;

    public static void ValidatePeriod(DateTimeOffset from, DateTimeOffset to)
    {
        if (to < from)
        {
            throw new TBankJuniorValidationException("'to' must be greater than or equal to 'from'.");
        }
    }

    public static void ValidateCreateSchools(TBankJuniorCreateSchoolsRequest request)
    {
        if (request.Schools is null || request.Schools.Count == 0)
        {
            throw new TBankJuniorValidationException($"{nameof(request.Schools)} must contain at least one school.");
        }

        if (request.Schools.Count > MaxSchoolsPerRequest)
        {
            throw new TBankJuniorValidationException(
                $"{nameof(request.Schools)} must contain at most {MaxSchoolsPerRequest} schools.");
        }
    }
}
