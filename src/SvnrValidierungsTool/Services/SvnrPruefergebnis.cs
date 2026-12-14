namespace SvnrValidierungsTool.Services;

/// <summary>Status eines einzelnen Prüfschritts.</summary>
public enum PruefStatus
{
    Bestanden,
    Fehlgeschlagen,
    NichtGeprueft
}

/// <summary>Genauer Grund, warum die Format-Prüfung fehlschlägt.</summary>
public enum FormatFehler
{
    Keiner,
    Leer,
    UngueltigeZeichen,
    LaufnummerBeginntMitNull,
    ZuKurz,
    ZuLang
}

/// <summary>Ergebnis eines Prüfschritts (z. B. "Format-Prüfung").</summary>
public record Pruefschritt(string Name, PruefStatus Status, string Meldung);

/// <summary>
/// Gesamtergebnis der SVNR-Validierung mit den drei Ebenen
/// Format, Prüfziffer und Geburtsdatum-Abgleich.
/// </summary>
public class SvnrPruefergebnis
{
    /// <summary>Die bereinigte SVNR (Leerzeichen entfernt).</summary>
    public string Svnr { get; init; } = string.Empty;

    public FormatFehler FormatFehler { get; init; }

    public required Pruefschritt Format { get; init; }
    public required Pruefschritt Pruefziffer { get; init; }
    public required Pruefschritt GeburtsdatumAbgleich { get; init; }

    /// <summary>True, wenn im Geburtsdatum der SVNR ein Überlauf-Monat (13, 14, 15) steht.</summary>
    public bool IstUeberlaufMonat { get; init; }

    /// <summary>Die SVNR ist nur gültig, wenn alle drei Prüfschritte bestanden sind.</summary>
    public bool IstGueltig =>
        Format.Status == PruefStatus.Bestanden &&
        Pruefziffer.Status == PruefStatus.Bestanden &&
        GeburtsdatumAbgleich.Status == PruefStatus.Bestanden;

    public IEnumerable<Pruefschritt> Schritte => [Format, Pruefziffer, GeburtsdatumAbgleich];

    /// <summary>Alle Fehlermeldungen in einem Text (für die Historie).</summary>
    public string? Fehlerbeschreibung
    {
        get
        {
            var fehler = Schritte
                .Where(s => s.Status != PruefStatus.Bestanden)
                .Select(s => $"{s.Name}: {s.Meldung}")
                .ToList();

            return fehler.Count == 0 ? null : string.Join(" | ", fehler);
        }
    }
}
