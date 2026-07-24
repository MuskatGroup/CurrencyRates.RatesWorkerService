namespace CurrencyRates.RatesWorker.Models;

/// <summary>
/// Курс одной валюты, полученный из XML ЦБ РФ.
/// </summary>
/// <param name="CharCode">Буквенный код валюты (например, USD).</param>
/// <param name="Name">Наименование валюты.</param>
/// <param name="Rate">Курс к рублю за одну единицу валюты.</param>
public sealed record CbrCurrencyRate(string CharCode, string Name, decimal Rate);
