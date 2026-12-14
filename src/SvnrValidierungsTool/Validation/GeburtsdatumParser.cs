using System.Globalization;

namespace SvnrValidierungsTool.Validation;

/// <summary>
/// Liest ein Geburtsdatum im Format TT.MM.JJJJ ein und prüft, ob es plausibel ist.
/// Wird vom Validierungs-Attribut und von der Echtzeit-Validierung gemeinsam verwendet.
/// </summary>
public static class GeburtsdatumParser
{
    public const string Format = "dd.MM.yyyy";

    /// <summary>Ältestes erlaubtes Geburtsdatum.</summary>
    public static readonly DateOnly Minimum = new(1900, 1, 1);

    public static bool TryParse(string? eingabe, out DateOnly datum, out string fehlermeldung)
    {
        datum = default;
        fehlermeldung = string.Empty;

        if (string.IsNullOrWhiteSpace(eingabe))
        {
            fehlermeldung = "Bitte ein Geburtsdatum eingeben.";
            return false;
        }

        if (!DateOnly.TryParseExact(eingabe.Trim(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out datum))
        {
            fehlermeldung = "Das Geburtsdatum muss im Format TT.MM.JJJJ sein und ein echtes Datum ergeben (z. B. 01.01.1980).";
            return false;
        }

        if (datum > DateOnly.FromDateTime(DateTime.Today))
        {
            fehlermeldung = "Das Geburtsdatum darf nicht in der Zukunft liegen.";
            return false;
        }

        if (datum < Minimum)
        {
            fehlermeldung = $"Das Geburtsdatum darf nicht vor dem {Minimum.ToString(Format)} liegen.";
            return false;
        }

        return true;
    }
}
