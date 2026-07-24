namespace CurrencyRates.RatesWorker.Persistence;

/// <summary>
/// Валюта и её курс к рублю (таблица <c>currency</c>).
/// </summary>
public sealed class Currency
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Rate { get; set; }
}
