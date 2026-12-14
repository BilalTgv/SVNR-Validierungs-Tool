using SvnrValidierungsTool.Validation;

namespace SvnrValidierungsTool.Tests;

public class GeburtsdatumParserTests
{
    [Fact]
    public void Gueltiges_Datum_wird_gelesen()
    {
        Assert.True(GeburtsdatumParser.TryParse("01.01.1980", out var datum, out _));
        Assert.Equal(new DateOnly(1980, 1, 1), datum);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1.1.1980")]
    [InlineData("1980-01-01")]
    [InlineData("31.02.1980")]
    [InlineData("29.02.1900")] // 1900 war kein Schaltjahr
    [InlineData("31.12.1899")] // zu alt
    public void Ungueltige_Eingaben_werden_abgelehnt(string eingabe)
    {
        Assert.False(GeburtsdatumParser.TryParse(eingabe, out _, out var fehlermeldung));
        Assert.False(string.IsNullOrEmpty(fehlermeldung));
    }

    [Fact]
    public void Datum_in_der_Zukunft_wird_abgelehnt()
    {
        var morgen = DateTime.Today.AddDays(1).ToString("dd.MM.yyyy");

        Assert.False(GeburtsdatumParser.TryParse(morgen, out _, out var fehlermeldung));
        Assert.Contains("Zukunft", fehlermeldung);
    }
}
