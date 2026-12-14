using SvnrValidierungsTool.Models;
using SvnrValidierungsTool.Services;

namespace SvnrValidierungsTool.Data;

/// <summary>
/// Befüllt eine leere Datenbank mit Testdaten, damit die Historie nicht leer ist.
/// Die Testdaten werden mit dem echten Validator geprüft – das Ergebnis ist also immer korrekt.
/// </summary>
public static class DbSeeder
{
    private static readonly (string Svnr, DateOnly Geburtsdatum, int MinutenZurueck)[] Testdaten =
    [
        ("1237010180", new DateOnly(1980, 1, 1), 300),   // gültig (Beispiel aus der Aufgabenstellung)
        ("4564150395", new DateOnly(1995, 3, 15), 270),  // gültig
        ("9879311299", new DateOnly(1999, 12, 31), 240), // gültig
        ("3111290200", new DateOnly(2000, 2, 29), 210),  // gültig (Schalttag)
        ("7535221303", new DateOnly(2003, 12, 22), 150), // gültig (Überlauf-Monat 13)
        ("1234010180", new DateOnly(1980, 1, 1), 120),   // ungültig: falsche Prüfziffer
        ("1237010180", new DateOnly(1980, 2, 1), 60),    // ungültig: Geburtsdatum passt nicht
        ("0123010180", new DateOnly(1980, 1, 1), 30),    // ungültig: Laufnummer beginnt mit 0
    ];

    public static void Seed(AppDbContext db, ISvnrValidator validator, IQrCodeService qrCodeService)
    {
        if (db.SvnrPruefungen.Any())
            return;

        foreach (var (svnr, geburtsdatum, minutenZurueck) in Testdaten)
        {
            var ergebnis = validator.Pruefen(svnr, geburtsdatum);
            var zeitpunkt = DateTime.Now.AddMinutes(-minutenZurueck);

            db.SvnrPruefungen.Add(new SvnrPruefung
            {
                Svnr = ergebnis.Svnr,
                Geburtsdatum = geburtsdatum,
                IstGueltig = ergebnis.IstGueltig,
                Fehlerbeschreibung = ergebnis.Fehlerbeschreibung,
                ValidiertAm = zeitpunkt,
                QrCodeDaten = qrCodeService.InhaltErstellen(ergebnis.Svnr, geburtsdatum, zeitpunkt, ergebnis.IstGueltig)
            });
        }

        db.SaveChanges();
    }
}
