namespace CurrencyRates.RatesWorker.Persistence;

public sealed class Currency
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Rate { get; set; }
}
