using CurrencyRates.RatesWorker.Models;

namespace CurrencyRates.RatesWorker.Persistence;

public interface ICurrencyUpsertRepository
{
    Task UpsertAsync(IReadOnlyList<CbrCurrencyRate> rates, CancellationToken cancellationToken);
}
