using CurrencyRates.RatesWorker.Models;

namespace CurrencyRates.RatesWorker.Persistence;

/// <summary>
/// Репозиторий upsert-операций для курсов валют в таблице <c>currency</c>.
/// </summary>
public interface ICurrencyUpsertRepository
{
    /// <summary>
    /// Вставляет новые или обновляет существующие записи курсов валют.
    /// </summary>
    /// <param name="rates">Курсы, полученные из XML ЦБ РФ.</param>
    /// <param name="cancellationToken">Токен отмены операции с БД.</param>
    Task UpsertAsync(IReadOnlyList<CbrCurrencyRate> rates, CancellationToken cancellationToken);
}
