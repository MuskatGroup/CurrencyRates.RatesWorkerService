using System.Globalization;
using System.Xml.Linq;
using CurrencyRates.RatesWorker.Models;

namespace CurrencyRates.RatesWorker.Parsing;

/// <summary>
/// Парсер XML-ответа ЦБ РФ с ежедневными курсами валют (элементы <c>Valute</c>).
/// </summary>
public sealed class CbrXmlParser
{
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Разбирает XML и вычисляет курс каждой валюты к рублю (<c>Value / Nominal</c>).
    /// </summary>
    /// <param name="xml">Текст XML-ответа ЦБ РФ.</param>
    /// <returns>Список распознанных курсов; некорректные элементы пропускаются.</returns>
    public IReadOnlyList<CbrCurrencyRate> Parse(string xml)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(xml);

        var document = XDocument.Parse(xml);
        var rates = new List<CbrCurrencyRate>();

        foreach (var valute in document.Descendants("Valute"))
        {
            var charCode = valute.Element("CharCode")?.Value?.Trim();
            var name = valute.Element("Name")?.Value?.Trim();
            var valueText = valute.Element("Value")?.Value?.Trim();
            var nominalText = valute.Element("Nominal")?.Value?.Trim();

            if (string.IsNullOrWhiteSpace(charCode)
                || string.IsNullOrWhiteSpace(name)
                || string.IsNullOrWhiteSpace(valueText)
                || string.IsNullOrWhiteSpace(nominalText))
            {
                continue;
            }

            if (!TryParseDecimal(valueText, out var value)
                || !TryParseDecimal(nominalText, out var nominal)
                || nominal == 0)
            {
                continue;
            }

            rates.Add(new CbrCurrencyRate(charCode, name, value / nominal));
        }

        return rates;
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        var normalized = text.Replace('\u00A0', ' ').Trim();

        return decimal.TryParse(normalized, NumberStyles.Number, RussianCulture, out value)
               || decimal.TryParse(
                   normalized.Replace(',', '.'),
                   NumberStyles.Number,
                   CultureInfo.InvariantCulture,
                   out value);
    }
}
