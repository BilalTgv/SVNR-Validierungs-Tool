using System.Text;
using QRCoder;

namespace SvnrValidierungsTool.Services;

public interface IQrCodeService
{
    /// <summary>Erzeugt den Text, der im QR-Code gespeichert wird.</summary>
    string InhaltErstellen(string svnr, DateOnly geburtsdatum, DateTime validiertAm, bool istGueltig);

    /// <summary>Erzeugt aus dem Text ein PNG-Bild (als Base64-Data-URL für ein &lt;img&gt;-Tag).</summary>
    string PngDataUrlErstellen(string inhalt);
}

/// <summary>
/// Erzeugt QR-Codes mit der Bibliothek QRCoder.
/// </summary>
public class QrCodeService : IQrCodeService
{
    /// <summary>Mindestgröße des Bildes laut Aufgabenstellung.</summary>
    public const int MindestGroessePixel = 300;

    public string InhaltErstellen(string svnr, DateOnly geburtsdatum, DateTime validiertAm, bool istGueltig)
    {
        var text = new StringBuilder();
        text.AppendLine("SVNR-Validierung");
        text.AppendLine($"SVNR: {svnr}");
        text.AppendLine($"Geburtsdatum: {geburtsdatum:dd.MM.yyyy}");
        text.AppendLine($"Validiert am: {validiertAm:dd.MM.yyyy HH:mm:ss}");
        text.Append($"Status: {(istGueltig ? "GÜLTIG" : "UNGÜLTIG")}");
        return text.ToString();
    }

    public string PngDataUrlErstellen(string inhalt)
    {
        using var generator = new QRCodeGenerator();
        using var daten = generator.CreateQrCode(inhalt, QRCodeGenerator.ECCLevel.Q, forceUtf8: true);

        // Anzahl Module (Kästchen) pro Seite inkl. Rand → Pixel pro Modul so wählen,
        // dass das Bild mindestens 300 x 300 Pixel groß ist.
        var module = daten.ModuleMatrix.Count;
        var pixelProModul = (int)Math.Ceiling((double)MindestGroessePixel / module);

        var png = new PngByteQRCode(daten).GetGraphic(pixelProModul);
        return "data:image/png;base64," + Convert.ToBase64String(png);
    }
}
