using CurrencyRates.RatesWorker.Parsing;

namespace CurrencyRates.RatesWorker.UnitTests;

public sealed class CbrXmlParserTests
{
    private readonly CbrXmlParser _parser = new();

    [Fact]
    public void Parse_SampleCbrXml_ReturnsExpectedRatesIncludingNonUnitNominal()
    {
        const string xml =
            """
            <?xml version="1.0" encoding="windows-1251"?>
            <ValCurs Date="21.07.2026" name="Foreign Currency Market">
              <Valute ID="R01235">
                <NumCode>840</NumCode>
                <CharCode>USD</CharCode>
                <Nominal>1</Nominal>
                <Name>Доллар США</Name>
                <Value>78,1234</Value>
              </Valute>
              <Valute ID="R01820">
                <NumCode>392</NumCode>
                <CharCode>JPY</CharCode>
                <Nominal>100</Nominal>
                <Name>Японских иен</Name>
                <Value>52,3456</Value>
              </Valute>
            </ValCurs>
            """;

        var rates = _parser.Parse(xml);

        Assert.Equal(2, rates.Count);

        var usd = Assert.Single(rates, rate => rate.CharCode == "USD");
        Assert.Equal("Доллар США", usd.Name);
        Assert.Equal(78.1234m, usd.Rate);

        var jpy = Assert.Single(rates, rate => rate.CharCode == "JPY");
        Assert.Equal("Японских иен", jpy.Name);
        Assert.Equal(0.523456m, jpy.Rate);
    }

    [Fact]
    public void Parse_SkipsIncompleteValuteNodes()
    {
        const string xml =
            """
            <ValCurs>
              <Valute>
                <CharCode>EUR</CharCode>
                <Nominal>1</Nominal>
                <Name>Евро</Name>
                <Value>90,00</Value>
              </Valute>
              <Valute>
                <CharCode>BAD</CharCode>
                <Name>Broken</Name>
              </Valute>
            </ValCurs>
            """;

        var rates = _parser.Parse(xml);

        var eur = Assert.Single(rates);
        Assert.Equal("EUR", eur.CharCode);
        Assert.Equal(90.00m, eur.Rate);
    }
}
