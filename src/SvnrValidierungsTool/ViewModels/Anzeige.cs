namespace SvnrValidierungsTool.ViewModels;

/// <summary>Kleine Hilfsfunktionen für die Darstellung in den Views.</summary>
public static class Anzeige
{
    /// <summary>"1237010180" → "1237 010180" (übliche Schreibweise der SVNR).</summary>
    public static string Svnr(string svnr) =>
        svnr.Length == 10 && svnr.All(char.IsAsciiDigit) ? $"{svnr[..4]} {svnr[4..]}" : svnr;

    public static string Datum(DateOnly datum) => datum.ToString("dd.MM.yyyy");

    public static string Zeitpunkt(DateTime zeitpunkt) => zeitpunkt.ToString("dd.MM.yyyy HH:mm:ss");
}
