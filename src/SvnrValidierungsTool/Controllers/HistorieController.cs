using Microsoft.AspNetCore.Mvc;
using SvnrValidierungsTool.Models;
using SvnrValidierungsTool.Services;
using SvnrValidierungsTool.ViewModels;

namespace SvnrValidierungsTool.Controllers;

/// <summary>
/// Validierungs-Historie: Übersicht aller Prüfungen und erneute Anzeige des QR-Codes.
/// </summary>
public class HistorieController : Controller
{
    private readonly ISvnrPruefungService _pruefungService;
    private readonly IQrCodeService _qrCodeService;

    public HistorieController(ISvnrPruefungService pruefungService, IQrCodeService qrCodeService)
    {
        _pruefungService = pruefungService;
        _qrCodeService = qrCodeService;
    }

    // GET: /Historie
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pruefungen = await _pruefungService.HistorieLadenAsync();
        var model = pruefungen.Select(ZuEintrag).ToList();
        return View(model);
    }

    // GET: /Historie/QrCode/5
    // Zeigt den gespeicherten QR-Code erneut an – es wird KEINE neue Validierung durchgeführt.
    [HttpGet]
    public async Task<IActionResult> QrCode(int id)
    {
        var pruefung = await _pruefungService.FindenAsync(id);
        if (pruefung is null)
        {
            return NotFound();
        }

        var model = new HistorieQrCodeViewModel
        {
            Eintrag = ZuEintrag(pruefung),
            QrCode = new QrCodeViewModel
            {
                Inhalt = pruefung.QrCodeDaten,
                BildDataUrl = _qrCodeService.PngDataUrlErstellen(pruefung.QrCodeDaten)
            }
        };

        return View(model);
    }

    private static HistorieEintragViewModel ZuEintrag(SvnrPruefung p) => new()
    {
        Id = p.Id,
        Svnr = p.Svnr,
        Geburtsdatum = p.Geburtsdatum,
        ValidiertAm = p.ValidiertAm,
        IstGueltig = p.IstGueltig,
        Fehlerbeschreibung = p.Fehlerbeschreibung
    };
}
