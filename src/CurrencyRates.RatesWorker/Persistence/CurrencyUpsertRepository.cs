using CurrencyRates.RatesWorker.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.RatesWorker.Persistence;

/// <summary>
/// Реализация upsert-репозитория курсов валют через EF Core.
/// </summary>
public sealed class CurrencyUpsertRepository : ICurrencyUpsertRepository
{
    private readonly WorkerDbContext _dbContext;
    private readonly ILogger<CurrencyUpsertRepository> _logger;

    /// <summary>
    /// Создаёт репозиторий с контекстом БД и логгером.
    /// </summary>
    public CurrencyUpsertRepository(WorkerDbContext dbContext, ILogger<CurrencyUpsertRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task UpsertAsync(IReadOnlyList<CbrCurrencyRate> rates, CancellationToken cancellationToken)
    {
        if (rates.Count == 0)
        {
            return;
        }

        var ids = rates.Select(rate => rate.CharCode).ToList();
        var existing = await _dbContext.Currencies
            .Where(currency => ids.Contains(currency.Id))
            .ToDictionaryAsync(currency => currency.Id, cancellationToken)
            .ConfigureAwait(false);

        var inserted = 0;
        var updated = 0;

        foreach (var rate in rates)
        {
            if (existing.TryGetValue(rate.CharCode, out var currency))
            {
                currency.Name = rate.Name;
                currency.Rate = rate.Rate;
                updated++;
            }
            else
            {
                _dbContext.Currencies.Add(new Currency
                {
                    Id = rate.CharCode,
                    Name = rate.Name,
                    Rate = rate.Rate
                });
                inserted++;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Currency upsert completed: {Inserted} inserted, {Updated} updated", inserted, updated);
    }
}
