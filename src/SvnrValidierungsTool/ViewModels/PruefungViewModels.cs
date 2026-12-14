using SvnrValidierungsTool.Services;

namespace SvnrValidierungsTool.ViewModels;

/// <summary>Daten für die Anzeige eines QR-Codes.</summary>
public class QrCodeViewModel
{
    /// <summary>Das PNG-Bild als Data-URL (data:image/png;base64,...).</summary>
    public string BildDataUrl { get; init; } = string.Empty;

    /// <summary>Der Text, der im QR-Code steckt.</summary>
    public string Inhalt { get; init; } = string.Empty;
}

/// <summary>Ergebnisseite direkt nach einer Prüfung.</summary>
public class ErgebnisViewModel
{
    public int Id { get; init; }
    public string Svnr { get; init; } = string.Empty;
    public DateOnly Geburtsdatum { get; init; }
    public DateTime ValidiertAm { get; init; }
    public bool IstGueltig { get; init; }
    public IReadOnlyList<Pruefschritt> Schritte { get; init; } = [];
    public required QrCodeViewModel QrCode { get; init; }
}

/// <summary>Eine Zeile in der Historie-Tabelle.</summary>
public class HistorieEintragViewModel
{
    public int Id { get; init; }
    public string Svnr { get; init; } = string.Empty;
    public DateOnly Geburtsdatum { get; init; }
    public DateTime ValidiertAm { get; init; }
    public bool IstGueltig { get; init; }
    public string? Fehlerbeschreibung { get; init; }
}

/// <summary>QR-Code einer früheren Prüfung aus der Historie (ohne neue Validierung).</summary>
public class HistorieQrCodeViewModel
{
    public required HistorieEintragViewModel Eintrag { get; init; }
    public required QrCodeViewModel QrCode { get; init; }
}

/// <summary>
/// Antwort der Echtzeit-Validierung (wird als JSON an das JavaScript geschickt).
/// Status-Werte: "leer", "unvollstaendig", "fehler", "ok"
/// </summary>
public class LiveValidierungViewModel
{
    public string SvnrStatus { get; init; } = "leer";
    public string SvnrMeldung { get; init; } = string.Empty;
    public string GeburtsdatumStatus { get; init; } = "leer";
    public string GeburtsdatumMeldung { get; init; } = string.Empty;
    public IReadOnlyList<LiveSchrittViewModel> Schritte { get; init; } = [];
    public bool IstGueltig { get; init; }
}

public class LiveSchrittViewModel
{
    public string Name { get; init; } = string.Empty;

    /// <summary>"bestanden", "fehlgeschlagen" oder "offen"</summary>
    public string Status { get; init; } = "offen";

    public string Meldung { get; init; } = string.Empty;
}
