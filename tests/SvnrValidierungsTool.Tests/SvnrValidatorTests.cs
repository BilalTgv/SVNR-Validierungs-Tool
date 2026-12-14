using SvnrValidierungsTool.Services;

namespace SvnrValidierungsTool.Tests;

public class SvnrValidatorTests
{
    private readonly SvnrValidator _validator = new();

    [Fact]
    public void Beispiel_aus_der_Aufgabenstellung_ist_gueltig()
    {
        var ergebnis = _validator.Pruefen("1237010180", new DateOnly(1980, 1, 1));

        Assert.True(ergebnis.IstGueltig);
        Assert.All(ergebnis.Schritte, s => Assert.Equal(PruefStatus.Bestanden, s.Status));
    }

    [Fact]
    public void Pruefziffer_wird_nach_Modulo_11_berechnet()
    {
        // 1*3 + 2*7 + 3*9 + 0*5 + 1*8 + 0*4 + 1*2 + 8*1 + 0*6 = 62 → 62 mod 11 = 7
        Assert.Equal(7, SvnrValidator.PruefzifferBerechnen("1237010180"));
    }

    [Theory]
    [InlineData("4564150395", 1995, 3, 15)]
    [InlineData("9879311299", 1999, 12, 31)]
    [InlineData("3111290200", 2000, 2, 29)]
    [InlineData("2005010100", 2000, 1, 1)]
    public void Gueltige_SVNR_werden_akzeptiert(string svnr, int jahr, int monat, int tag)
    {
        Assert.True(_validator.Pruefen(svnr, new DateOnly(jahr, monat, tag)).IstGueltig);
    }

    [Fact]
    public void Leerzeichen_werden_ignoriert()
    {
        var ergebnis = _validator.Pruefen(" 1237 010180 ", new DateOnly(1980, 1, 1));

        Assert.True(ergebnis.IstGueltig);
        Assert.Equal("1237010180", ergebnis.Svnr);
    }

    [Theory]
    [InlineData("", FormatFehler.Leer)]
    [InlineData(null, FormatFehler.Leer)]
    [InlineData("12370101", FormatFehler.ZuKurz)]
    [InlineData("12370101800", FormatFehler.ZuLang)]
    [InlineData("12370101a0", FormatFehler.UngueltigeZeichen)]
    [InlineData("1237-010180", FormatFehler.UngueltigeZeichen)]
    [InlineData("0237010180", FormatFehler.LaufnummerBeginntMitNull)]
    public void Formatfehler_werden_erkannt(string? svnr, FormatFehler erwartet)
    {
        var ergebnis = _validator.Pruefen(svnr, new DateOnly(1980, 1, 1));

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(erwartet, ergebnis.FormatFehler);
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.Format.Status);
        // Ohne gültiges Format werden die weiteren Schritte nicht geprüft
        Assert.Equal(PruefStatus.NichtGeprueft, ergebnis.Pruefziffer.Status);
        Assert.Equal(PruefStatus.NichtGeprueft, ergebnis.GeburtsdatumAbgleich.Status);
    }

    [Fact]
    public void Falsche_Pruefziffer_ist_ungueltig()
    {
        var ergebnis = _validator.Pruefen("1234010180", new DateOnly(1980, 1, 1));

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.Pruefziffer.Status);
        Assert.Equal(PruefStatus.Bestanden, ergebnis.GeburtsdatumAbgleich.Status);
    }

    [Fact]
    public void Rest_10_ergibt_keine_gueltige_Prueffziffer()
    {
        // Laufnummer 100, Datum 010180: 1*3 + 0 + 0 + 0*5 + 1*8 + 0*4 + 1*2 + 8*1 + 0*6 = 21 → 21 mod 11 = 10
        Assert.Equal(10, SvnrValidator.PruefzifferBerechnen("1000010180"));

        var ergebnis = _validator.Pruefen("1000010180", new DateOnly(1980, 1, 1));
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.Pruefziffer.Status);
        Assert.Contains("Rest 10", ergebnis.Pruefziffer.Meldung);
    }

    [Theory]
    [InlineData(1980, 2, 1)]   // falscher Monat
    [InlineData(1980, 1, 2)]   // falscher Tag
    [InlineData(1981, 1, 1)]   // falsches Jahr
    public void Abweichendes_Geburtsdatum_ist_ungueltig(int jahr, int monat, int tag)
    {
        var ergebnis = _validator.Pruefen("1237010180", new DateOnly(jahr, monat, tag));

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(PruefStatus.Bestanden, ergebnis.Pruefziffer.Status);
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.GeburtsdatumAbgleich.Status);
    }

    [Theory]
    [InlineData("7535221303", 2003, 12, 22)] // Überlauf-Monat 13
    [InlineData("7535221303", 2003, 5, 22)]  // Überlauf-Monat passt zu jedem Monat
    public void Ueberlauf_Monate_werden_akzeptiert(string svnr, int jahr, int monat, int tag)
    {
        var ergebnis = _validator.Pruefen(svnr, new DateOnly(jahr, monat, tag));

        Assert.True(ergebnis.IstGueltig);
        Assert.True(ergebnis.IstUeberlaufMonat);
    }

    [Theory]
    [InlineData(14)]
    [InlineData(15)]
    public void Alle_Ueberlauf_Monate_werden_erkannt(int monat)
    {
        var svnr = MitPruefziffer($"123?22{monat}03");
        var ergebnis = _validator.Pruefen(svnr, new DateOnly(2003, 7, 22));

        Assert.True(ergebnis.IstGueltig);
        Assert.True(ergebnis.IstUeberlaufMonat);
    }

    [Fact]
    public void Ueberlauf_Monat_mit_falschem_Tag_ist_ungueltig()
    {
        var ergebnis = _validator.Pruefen("7535221303", new DateOnly(2003, 12, 23));

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.GeburtsdatumAbgleich.Status);
    }

    [Fact]
    public void Monat_16_ist_kein_gueltiges_Datum()
    {
        var svnr = MitPruefziffer("124?011680");
        var ergebnis = _validator.Pruefen(svnr, new DateOnly(1980, 1, 1));

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(PruefStatus.Fehlgeschlagen, ergebnis.GeburtsdatumAbgleich.Status);
    }

    [Fact]
    public void Hundertjaehrige_JJ_wird_nur_zweistellig_verglichen()
    {
        // 1925 und 2025 ergeben beide "25"
        var svnr = MitPruefziffer("123?010125");

        Assert.True(_validator.Pruefen(svnr, new DateOnly(1925, 1, 1)).IstGueltig);
        Assert.True(_validator.Pruefen(svnr, new DateOnly(2025, 1, 1)).IstGueltig);
    }

    [Fact]
    public void Ohne_Geburtsdatum_wird_der_Abgleich_nicht_durchgefuehrt()
    {
        var ergebnis = _validator.Pruefen("1237010180", null);

        Assert.False(ergebnis.IstGueltig);
        Assert.Equal(PruefStatus.Bestanden, ergebnis.Pruefziffer.Status);
        Assert.Equal(PruefStatus.NichtGeprueft, ergebnis.GeburtsdatumAbgleich.Status);
    }

    /// <summary>Ersetzt das "?" (4. Stelle) durch die korrekt berechnete Prüfziffer.</summary>
    private static string MitPruefziffer(string vorlage)
    {
        var ziffer = SvnrValidator.PruefzifferBerechnen(vorlage.Replace('?', '0'));
        Assert.NotEqual(10, ziffer);
        return vorlage.Replace('?', (char)('0' + ziffer));
    }
}
