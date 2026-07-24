using CurrencyRates.RatesWorker.Clients;
using CurrencyRates.RatesWorker.Options;
using CurrencyRates.RatesWorker.Persistence;
using Microsoft.Extensions.Options;

namespace CurrencyRates.RatesWorker.Workers;

/// <summary>
/// Фоновый сервис периодической синхронизации курсов валют с сайта ЦБ РФ.
/// </summary>
public sealed class RatesSyncWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CbrSyncOptions _options;
    private readonly ILogger<RatesSyncWorker> _logger;

    /// <summary>
    /// Создаёт worker с фабрикой scope, настройками синхронизации и логгером.
    /// </summary>
    public RatesSyncWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<CbrSyncOptions> options,
        ILogger<RatesSyncWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Rates sync worker started. Interval={Interval}, Url={Url}",
            _options.Interval,
            _options.Url);

        while (!stoppingToken.IsCancellationRequested)
        {
            await SyncWithRetryAsync(stoppingToken).ConfigureAwait(false);

            try
            {
                await Task.Delay(_options.Interval, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Rates sync worker stopped");
    }

    private async Task SyncWithRetryAsync(CancellationToken stoppingToken)
    {
        var delays = _options.RetryDelaysSeconds is { Length: > 0 }
            ? _options.RetryDelaysSeconds
            : [2, 5, 10];

        var maxAttempts = Math.Max(1, _options.MaxRetryAttempts);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var client = scope.ServiceProvider.GetRequiredService<CbrClient>();
                var repository = scope.ServiceProvider.GetRequiredService<ICurrencyUpsertRepository>();

                var rates = await client.FetchRatesAsync(stoppingToken).ConfigureAwait(false);
                await repository.UpsertAsync(rates, stoppingToken).ConfigureAwait(false);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "CBR sync failed on attempt {Attempt}/{MaxAttempts}",
                    attempt,
                    maxAttempts);

                if (attempt >= maxAttempts)
                {
                    break;
                }

                var delayIndex = Math.Min(attempt - 1, delays.Length - 1);
                var delay = TimeSpan.FromSeconds(delays[delayIndex]);

                try
                {
                    await Task.Delay(delay, stoppingToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
            }
        }
    }
}
