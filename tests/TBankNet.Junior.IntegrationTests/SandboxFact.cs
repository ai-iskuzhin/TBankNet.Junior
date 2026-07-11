namespace TBankNet.Junior.IntegrationTests;

/// <summary>
/// Настройки прогона интеграционных тестов против песочницы T-API «Джуниор».
/// </summary>
/// <remarks>
/// Песочница публичная и не требует секретов: авторизация — Bearer-токен <c>TBankSandboxToken</c>,
/// mTLS-сертификат не нужен. Тесты обращаются к реальной сети, поэтому по умолчанию пропускаются
/// и включаются переменной окружения <c>TBANK_JUNIOR_SANDBOX_TESTS</c>.
/// </remarks>
internal static class SandboxSettings
{
    /// <summary>
    /// Включены ли интеграционные тесты песочницы (<c>TBANK_JUNIOR_SANDBOX_TESTS=1</c>).
    /// </summary>
    public static bool Enabled =>
        Environment.GetEnvironmentVariable("TBANK_JUNIOR_SANDBOX_TESTS") is "1" or "true" or "TRUE" or "yes";

    /// <summary>
    /// Токен для песочницы. По умолчанию публичный <c>TBankSandboxToken</c>,
    /// можно переопределить переменной <c>TBANK_JUNIOR_SANDBOX_TOKEN</c>.
    /// </summary>
    public static string Token =>
        Environment.GetEnvironmentVariable("TBANK_JUNIOR_SANDBOX_TOKEN") is { Length: > 0 } token
            ? token
            : "TBankSandboxToken";
}

/// <summary>
/// <c>[Fact]</c>, который выполняется только при явно включённых тестах песочницы
/// (<c>TBANK_JUNIOR_SANDBOX_TESTS=1</c>). Иначе тест пропускается, чтобы обычный прогон
/// оставался герметичным (без обращения к сети).
/// </summary>
public sealed class SandboxFactAttribute : FactAttribute
{
    public SandboxFactAttribute()
    {
        if (!SandboxSettings.Enabled)
        {
            Skip = "Задайте TBANK_JUNIOR_SANDBOX_TESTS=1, чтобы запустить интеграционные тесты песочницы T-API «Джуниор».";
        }
    }
}
