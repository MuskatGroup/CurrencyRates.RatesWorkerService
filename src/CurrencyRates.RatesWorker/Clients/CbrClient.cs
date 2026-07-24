using System.Text;
using CurrencyRates.RatesWorker.Models;
using CurrencyRates.RatesWorker.Options;
using CurrencyRates.RatesWorker.Parsing;
using Microsoft.Extensions.Options;

namespace CurrencyRates.RatesWorker.Clients;

/// <summary>
/// HTTP-клиент для загрузки XML с курсами валют с сайта ЦБ РФ.
/// </summary>
public sealed class CbrClient
{
    private static readonly Encoding Windows1251 = Encoding.GetEncoding("windows-1251");

    private readonly HttpClient _httpClient;
    private readonly CbrXmlParser _parser;
    private readonly CbrSyncOptions _options;
    private readonly ILogger<CbrClient> _logger;

    /// <summary>
    /// Создаёт клиент с настроенным <see cref="HttpClient"/>, парсером и параметрами синхронизации.
    /// </summary>
    public CbrClient(
        HttpClient httpClient,
        CbrXmlParser parser,
        IOptions<CbrSyncOptions> options,
        ILogger<CbrClient> logger)
    {
        _httpClient = httpClient;
        _parser = parser;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Загружает XML с курсами валют и возвращает распарсенный список.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Список курсов валют к рублю.</returns>
    public async Task<IReadOnlyList<CbrCurrencyRate>> FetchRatesAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching CBR rates from {Url}", _options.Url);

        await using var stream = await _httpClient
            .GetStreamAsync(_options.Url, cancellationToken)
            .ConfigureAwait(false);

        using var reader = new StreamReader(stream, Windows1251, detectEncodingFromByteOrderMarks: true);
        var xml = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);

        var rates = _parser.Parse(xml);
        if (rates.Count == 0)
        {
            _logger.LogWarning("CBR XML parsed successfully but contained no currency rates");
        }
        else
        {
            _logger.LogInformation("Parsed {Count} currency rates from CBR", rates.Count);
        }

        return rates;
    }
}
