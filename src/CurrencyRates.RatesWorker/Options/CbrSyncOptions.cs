namespace CurrencyRates.RatesWorker.Options;

/// <summary>
/// Настройки периодической синхронизации курсов валют с сайта ЦБ РФ.
/// </summary>
public sealed class CbrSyncOptions
{
    /// <summary>Имя секции конфигурации (<c>Cbr</c>).</summary>
    public const string SectionName = "Cbr";

    public string Url { get; set; } = "http://www.cbr.ru/scripts/XML_daily.asp";

    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(1);

    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>Задержки между повторными попытками (секунды): 2, 5, 10.</summary>
    public int[] RetryDelaysSeconds { get; set; } = [2, 5, 10];
}
