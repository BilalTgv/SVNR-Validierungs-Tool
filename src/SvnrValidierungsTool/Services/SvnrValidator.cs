namespace SvnrValidierungsTool.Services;

public interface ISvnrValidator
{
    /// <summary>Prüft eine SVNR auf allen drei Ebenen.</summary>
    /// <param name="svnr">Die eingegebene SVNR (Leerzeichen sind erlaubt und werden entfernt).</param>
    /// <param name="geburtsdatum">Das eingegebene Geburtsdatum oder null, wenn (noch) keines vorhanden ist.</param>
    SvnrPruefergebnis Pruefen(string? svnr, DateOnly? geburtsdatum);
}

/// <summary>
/// Validierung einer österreichischen Sozialversicherungsnummer (SVNR).
///
/// Aufbau: LLLPTTMMJJ
///   LLL    = Laufnummer (erste Ziffer darf nicht 0 sein)
///   P      = Prüfziffer
///   TTMMJJ = Geburtsdatum
///
/// Prüfziffer (Modulo-11-Verfahren):
///   Jede Ziffer wird mit einem Gewichtungsfaktor multipliziert:
///   Stelle:  1  2  3  (4)  5  6  7  8  9  10
///   Faktor:  3  7  9  (-)  5  8  4  2  1   6
///   Die Summe wird durch 11 geteilt, der Rest ist die Prüfziffer.
///   Ist der Rest 10, wird diese Laufnummer nicht vergeben → SVNR ungültig.
/// </summary>
public class SvnrValidator : ISvnrValidator
{
    public const int SvnrLaenge = 10;

    /// <summary>Gewichtungsfaktoren für die Stellen 1–10 (die 4. Stelle ist die Prüfziffer selbst und hat Faktor 0).</summary>
    public static readonly int[] Gewichtung = [3, 7, 9, 0, 5, 8, 4, 2, 1, 6];

    /// <summary>Monate, die bei "Überlauf" verwendet werden (mehr als 999 Geburten an einem Tag).</summary>
    public static readonly int[] UeberlaufMonate = [13, 14, 15];

    private const string NameFormat = "Format-Prüfung";
    private const string NamePruefziffer = "Prüfziffer";
    private const string NameGeburtsdatum = "Geburtsdatum-Abgleich";

    public SvnrPruefergebnis Pruefen(string? svnr, DateOnly? geburtsdatum)
    {
        var bereinigt = Bereinigen(svnr);

        // ---------- a) Format-Prüfung ----------
        var (formatFehler, formatMeldung) = FormatPruefen(bereinigt);

        if (formatFehler != FormatFehler.Keiner)
        {
            // Ohne gültiges Format können die anderen Prüfungen nicht durchgeführt werden.
            return new SvnrPruefergebnis
            {
                Svnr = bereinigt,
                FormatFehler = formatFehler,
                Format = new Pruefschritt(NameFormat, PruefStatus.Fehlgeschlagen, formatMeldung),
                Pruefziffer = new Pruefschritt(NamePruefziffer, PruefStatus.NichtGeprueft, "Nicht geprüft – zuerst muss das Format stimmen."),
                GeburtsdatumAbgleich = new Pruefschritt(NameGeburtsdatum, PruefStatus.NichtGeprueft, "Nicht geprüft – zuerst muss das Format stimmen.")
            };
        }

        // ---------- b) Prüfziffer ----------
        var pruefziffer = PruefzifferPruefen(bereinigt);

        // ---------- c) Geburtsdatum-Abgleich ----------
        var (abgleich, istUeberlauf) = GeburtsdatumPruefen(bereinigt, geburtsdatum);

        return new SvnrPruefergebnis
        {
            Svnr = bereinigt,
            FormatFehler = FormatFehler.Keiner,
            Format = new Pruefschritt(NameFormat, PruefStatus.Bestanden, formatMeldung),
            Pruefziffer = pruefziffer,
            GeburtsdatumAbgleich = abgleich,
            IstUeberlaufMonat = istUeberlauf
        };
    }

    /// <summary>Entfernt Leerzeichen (z. B. "1237 010180" → "1237010180").</summary>
    public static string Bereinigen(string? svnr) =>
        string.Concat((svnr ?? string.Empty).Where(c => !char.IsWhiteSpace(c)));

    /// <summary>
    /// Berechnet die Prüfziffer nach dem Modulo-11-Verfahren.
    /// Gibt den Rest (0–10) zurück; 10 bedeutet "keine gültige Prüfziffer möglich".
    /// </summary>
    public static int PruefzifferBerechnen(string svnr)
    {
        var summe = 0;
        for (var i = 0; i < SvnrLaenge; i++)
        {
            summe += (svnr[i] - '0') * Gewichtung[i];
        }

        return summe % 11;
    }

    private static (FormatFehler Fehler, string Meldung) FormatPruefen(string svnr)
    {
        if (svnr.Length == 0)
            return (FormatFehler.Leer, "Bitte eine Sozialversicherungsnummer eingeben.");

        if (!svnr.All(char.IsAsciiDigit))
            return (FormatFehler.UngueltigeZeichen, "Die SVNR darf nur Ziffern (0–9) enthalten.");

        if (svnr[0] == '0')
            return (FormatFehler.LaufnummerBeginntMitNull, "Die erste Ziffer der Laufnummer darf nicht 0 sein.");

        if (svnr.Length < SvnrLaenge)
            return (FormatFehler.ZuKurz, $"Die SVNR muss genau 10 Ziffern haben (noch {SvnrLaenge - svnr.Length} fehlen).");

        if (svnr.Length > SvnrLaenge)
            return (FormatFehler.ZuLang, $"Die SVNR muss genau 10 Ziffern haben (eingegeben: {svnr.Length}).");

        return (FormatFehler.Keiner, "10 Ziffern, Laufnummer beginnt nicht mit 0.");
    }

    private static Pruefschritt PruefzifferPruefen(string svnr)
    {
        var berechnet = PruefzifferBerechnen(svnr);
        var angegeben = svnr[3] - '0';

        if (berechnet == 10)
        {
            return new Pruefschritt(NamePruefziffer, PruefStatus.Fehlgeschlagen,
                "Die Berechnung ergibt Rest 10 – für diese Laufnummer gibt es keine gültige Prüfziffer.");
        }

        if (berechnet != angegeben)
        {
            return new Pruefschritt(NamePruefziffer, PruefStatus.Fehlgeschlagen,
                $"Die Prüfziffer (4. Stelle) ist {angegeben}, berechnet wurde aber {berechnet}.");
        }

        return new Pruefschritt(NamePruefziffer, PruefStatus.Bestanden,
            $"Prüfziffer {berechnet} ist korrekt (Modulo 11).");
    }

    private static (Pruefschritt Schritt, bool IstUeberlauf) GeburtsdatumPruefen(string svnr, DateOnly? geburtsdatum)
    {
        // Die letzten 6 Ziffern: TTMMJJ
        var tag = int.Parse(svnr.Substring(4, 2));
        var monat = int.Parse(svnr.Substring(6, 2));
        var jahr = int.Parse(svnr.Substring(8, 2));

        var istUeberlauf = UeberlaufMonate.Contains(monat);

        if (tag is < 1 or > 31 || monat is < 1 or > 15)
        {
            return (new Pruefschritt(NameGeburtsdatum, PruefStatus.Fehlgeschlagen,
                $"Die letzten 6 Ziffern ({svnr[4..]}) sind kein gültiges Datum (TTMMJJ)."), istUeberlauf);
        }

        if (geburtsdatum is null)
        {
            return (new Pruefschritt(NameGeburtsdatum, PruefStatus.NichtGeprueft,
                "Bitte ein gültiges Geburtsdatum eingeben."), istUeberlauf);
        }

        var datum = geburtsdatum.Value;
        var fehler = new List<string>();

        if (tag != datum.Day)
            fehler.Add($"Tag {tag:00} ≠ {datum.Day:00}");

        // Überlauf-Monate (13, 14, 15) passen zu jedem Monat – nur Tag und Jahr werden verglichen.
        if (!istUeberlauf && monat != datum.Month)
            fehler.Add($"Monat {monat:00} ≠ {datum.Month:00}");

        // Die SVNR enthält nur zweistellige Jahre (JJ). 1925 und 2025 ergeben daher beide "25"
        // – deshalb werden nur die letzten beiden Ziffern verglichen (wichtig für 100-Jährige).
        if (jahr != datum.Year % 100)
            fehler.Add($"Jahr {jahr:00} ≠ {datum.Year % 100:00}");

        if (fehler.Count > 0)
        {
            return (new Pruefschritt(NameGeburtsdatum, PruefStatus.Fehlgeschlagen,
                $"Das Datum in der SVNR ({svnr[4..]}) passt nicht zum Geburtsdatum: {string.Join(", ", fehler)}."), istUeberlauf);
        }

        var meldung = istUeberlauf
            ? $"Überlauf-Monat {monat} erkannt – Tag und Jahr stimmen mit dem Geburtsdatum überein."
            : "Das Datum in der SVNR stimmt mit dem Geburtsdatum überein.";

        return (new Pruefschritt(NameGeburtsdatum, PruefStatus.Bestanden, meldung), istUeberlauf);
    }
}
