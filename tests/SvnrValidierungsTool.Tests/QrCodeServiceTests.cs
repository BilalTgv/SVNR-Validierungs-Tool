using SvnrValidierungsTool.Services;

namespace SvnrValidierungsTool.Tests;

public class QrCodeServiceTests
{
    private readonly QrCodeService _service = new();

    [Fact]
    public void Inhalt_enthaelt_alle_geforderten_Angaben()
    {
        var inhalt = _service.InhaltErstellen("1237010180", new DateOnly(1980, 1, 1), new DateTime(2026, 12, 14, 10, 30, 0), true);

        Assert.Contains("SVNR: 1237010180", inhalt);
        Assert.Contains("Geburtsdatum: 01.01.1980", inhalt);
        Assert.Contains("Validiert am: 14.12.2026 10:30:00", inhalt);
        Assert.Contains("Status: GÜLTIG", inhalt);
    }

    [Fact]
    public void Bild_ist_mindestens_300_x_300_Pixel_gross()
    {
        var dataUrl = _service.PngDataUrlErstellen("SVNR: 1237010180");

        Assert.StartsWith("data:image/png;base64,", dataUrl);

        var png = Convert.FromBase64String(dataUrl["data:image/png;base64,".Length..]);

        // Im PNG-Header (IHDR) stehen Breite und Höhe ab Byte 16 (Big Endian)
        var breite = (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];
        var hoehe = (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23];

        Assert.True(breite >= 300, $"Breite {breite} < 300");
        Assert.True(hoehe >= 300, $"Höhe {hoehe} < 300");
    }
}
