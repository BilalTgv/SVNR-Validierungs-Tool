using Microsoft.EntityFrameworkCore;
using SvnrValidierungsTool.Data;
using SvnrValidierungsTool.Models;

namespace SvnrValidierungsTool.Services;

public interface ISvnrPruefungService
{
    /// <summary>Validiert die SVNR, erzeugt die QR-Code-Daten und speichert alles in der Historie.</summary>
    Task<SvnrPruefung> PruefenUndSpeichernAsync(string svnr, DateOnly geburtsdatum);

    /// <summary>Alle Prüfungen, neueste zuerst.</summary>
    Task<List<SvnrPruefung>> HistorieLadenAsync();

    Task<SvnrPruefung?> FindenAsync(int id);
}

/// <summary>
/// Verbindet Validierung, QR-Code-Erzeugung und Datenbank.
/// Der Controller ruft nur diesen Service auf und bleibt dadurch schlank.
/// </summary>
public class SvnrPruefungService : ISvnrPruefungService
{
    private readonly AppDbContext _db;
    private readonly ISvnrValidator _validator;
    private readonly IQrCodeService _qrCodeService;

    public SvnrPruefungService(AppDbContext db, ISvnrValidator validator, IQrCodeService qrCodeService)
    {
        _db = db;
        _validator = validator;
        _qrCodeService = qrCodeService;
    }

    public async Task<SvnrPruefung> PruefenUndSpeichernAsync(string svnr, DateOnly geburtsdatum)
    {
        var ergebnis = _validator.Pruefen(svnr, geburtsdatum);
        var jetzt = DateTime.Now;

        var pruefung = new SvnrPruefung
        {
            Svnr = ergebnis.Svnr,
            Geburtsdatum = geburtsdatum,
            IstGueltig = ergebnis.IstGueltig,
            Fehlerbeschreibung = Kuerzen(ergebnis.Fehlerbeschreibung, 500),
            ValidiertAm = jetzt,
            QrCodeDaten = _qrCodeService.InhaltErstellen(ergebnis.Svnr, geburtsdatum, jetzt, ergebnis.IstGueltig)
        };

        _db.SvnrPruefungen.Add(pruefung);
        await _db.SaveChangesAsync();

        return pruefung;
    }

    public Task<List<SvnrPruefung>> HistorieLadenAsync() =>
        _db.SvnrPruefungen
            .AsNoTracking()
            .OrderByDescending(p => p.ValidiertAm)
            .ThenByDescending(p => p.Id)
            .ToListAsync();

    public Task<SvnrPruefung?> FindenAsync(int id) =>
        _db.SvnrPruefungen.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    private static string? Kuerzen(string? text, int maxLaenge) =>
        text is null || text.Length <= maxLaenge ? text : text[..maxLaenge];
}
