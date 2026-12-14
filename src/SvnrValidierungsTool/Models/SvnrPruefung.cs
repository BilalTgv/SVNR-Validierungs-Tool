using System.ComponentModel.DataAnnotations;

namespace SvnrValidierungsTool.Models;

/// <summary>
/// Entity für die Validierungs-Historie.
/// Jede durchgeführte Prüfung wird als ein Datensatz in der Tabelle "SvnrPruefungen" gespeichert.
/// </summary>
public class SvnrPruefung
{
    public int Id { get; set; }

    /// <summary>Die eingegebene Sozialversicherungsnummer (so wie eingegeben, ohne Leerzeichen).</summary>
    [Required]
    [MaxLength(20)]
    public string Svnr { get; set; } = string.Empty;

    /// <summary>Das eingegebene Geburtsdatum.</summary>
    public DateOnly Geburtsdatum { get; set; }

    /// <summary>Validierungsergebnis: true = gültig, false = ungültig.</summary>
    public bool IstGueltig { get; set; }

    /// <summary>Kurze Begründung bei ungültigem Ergebnis (mehrere Fehler durch " | " getrennt).</summary>
    [MaxLength(500)]
    public string? Fehlerbeschreibung { get; set; }

    /// <summary>
    /// Inhalt (Text), der im QR-Code kodiert ist. Aus diesem Text kann der QR-Code
    /// jederzeit wieder erzeugt werden, ohne die Prüfung erneut durchzuführen.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string QrCodeDaten { get; set; } = string.Empty;

    /// <summary>Zeitpunkt der Validierung.</summary>
    public DateTime ValidiertAm { get; set; }

    /// <summary>Wird automatisch beim Speichern gesetzt (siehe AppDbContext).</summary>
    public DateTime ErstelltAm { get; set; }

    /// <summary>Wird automatisch bei jeder Änderung gesetzt (siehe AppDbContext).</summary>
    public DateTime GeaendertAm { get; set; }
}
