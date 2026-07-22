namespace CurrencyRates.RatesWorker.Options;

public sealed class CbrSyncOptions
{
    public const string SectionName = "Cbr";

    public string Url { get; set; } = "http://www.cbr.ru/scripts/XML_daily.asp";

    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(1);

    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>Backoff delays between retries (seconds): 2, 5, 10.</summary>
    public int[] RetryDelaysSeconds { get; set; } = [2, 5, 10];
}
