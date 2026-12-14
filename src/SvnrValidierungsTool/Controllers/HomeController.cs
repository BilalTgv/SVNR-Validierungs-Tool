using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SvnrValidierungsTool.Models;
using SvnrValidierungsTool.Services;
using SvnrValidierungsTool.Validation;
using SvnrValidierungsTool.ViewModels;

namespace SvnrValidierungsTool.Controllers;

/// <summary>
/// Startseite: Eingabeformular, Echtzeit-Validierung und Ergebnisseite.
/// </summary>
public class HomeController : Controller
{
    private readonly ISvnrValidator _validator;
    private readonly IQrCodeService _qrCodeService;
    private readonly ISvnrPruefungService _pruefungService;

    public HomeController(ISvnrValidator validator, IQrCodeService qrCodeService, ISvnrPruefungService pruefungService)
    {
        _validator = validator;
        _qrCodeService = qrCodeService;
        _pruefungService = pruefungService;
    }

    // GET: /
    [HttpGet]
    public IActionResult Index()
    {
        return View(new SvnrFormularViewModel());
    }

    // POST: /  → prüfen, speichern und zur Ergebnisseite weiterleiten
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SvnrFormularViewModel formular)
    {
        // Pflichtfelder und Geburtsdatum (Custom Attribute) prüfen
        if (!ModelState.IsValid)
        {
            return View(formular);
        }

        GeburtsdatumParser.TryParse(formular.Geburtsdatum, out var geburtsdatum, out _);

        var pruefung = await _pruefungService.PruefenUndSpeichernAsync(formular.Svnr!, geburtsdatum);

        // Post-Redirect-Get: ein Neuladen der Seite speichert die Prüfung nicht doppelt
        return RedirectToAction(nameof(Ergebnis), new { id = pruefung.Id });
    }

    // GET: /Home/Ergebnis/5
    [HttpGet]
    public async Task<IActionResult> Ergebnis(int id)
    {
        var pruefung = await _pruefungService.FindenAsync(id);
        if (pruefung is null)
        {
            return NotFound();
        }

        // Die einzelnen Prüfschritte werden für die Anzeige aus den gespeicherten Daten aufbereitet.
        var ergebnis = _validator.Pruefen(pruefung.Svnr, pruefung.Geburtsdatum);

        var model = new ErgebnisViewModel
        {
            Id = pruefung.Id,
            Svnr = pruefung.Svnr,
            Geburtsdatum = pruefung.Geburtsdatum,
            ValidiertAm = pruefung.ValidiertAm,
            IstGueltig = pruefung.IstGueltig,
            Schritte = ergebnis.Schritte.ToList(),
            QrCode = new QrCodeViewModel
            {
                Inhalt = pruefung.QrCodeDaten,
                BildDataUrl = _qrCodeService.PngDataUrlErstellen(pruefung.QrCodeDaten)
            }
        };

        return View(model);
    }

    // POST: /Home/Live  → Echtzeit-Validierung während der Eingabe (speichert nichts)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Live(SvnrFormularViewModel formular)
    {
        // --- Geburtsdatum ---
        string datumStatus;
        string datumMeldung;
        DateOnly? geburtsdatum = null;

        if (string.IsNullOrWhiteSpace(formular.Geburtsdatum))
        {
            (datumStatus, datumMeldung) = ("leer", "Format: TT.MM.JJJJ");
        }
        else if (GeburtsdatumParser.TryParse(formular.Geburtsdatum, out var datum, out var fehler))
        {
            (datumStatus, datumMeldung) = ("ok", "Gültiges Datum.");
            geburtsdatum = datum;
        }
        else if (formular.Geburtsdatum.Trim().Length < GeburtsdatumParser.Format.Length
                 && formular.Geburtsdatum.All(c => char.IsAsciiDigit(c) || c == '.'))
        {
            (datumStatus, datumMeldung) = ("unvollstaendig", "Format: TT.MM.JJJJ");
        }
        else
        {
            (datumStatus, datumMeldung) = ("fehler", fehler);
        }

        // --- SVNR ---
        var ergebnis = _validator.Pruefen(formular.Svnr, geburtsdatum);

        var (svnrStatus, svnrMeldung) = ergebnis.FormatFehler switch
        {
            FormatFehler.Leer => ("leer", "10 Ziffern, z. B. 1237010180"),
            FormatFehler.ZuKurz => ("unvollstaendig", ergebnis.Format.Meldung),
            FormatFehler.Keiner when ergebnis.Pruefziffer.Status == PruefStatus.Fehlgeschlagen
                => ("fehler", ergebnis.Pruefziffer.Meldung),
            FormatFehler.Keiner => ("ok", "Format und Prüfziffer sind korrekt."),
            _ => ("fehler", ergebnis.Format.Meldung)
        };

        var model = new LiveValidierungViewModel
        {
            SvnrStatus = svnrStatus,
            SvnrMeldung = svnrMeldung,
            GeburtsdatumStatus = datumStatus,
            GeburtsdatumMeldung = datumMeldung,
            IstGueltig = ergebnis.IstGueltig,
            Schritte = ergebnis.Schritte.Select(s => new LiveSchrittViewModel
            {
                Name = s.Name,
                Meldung = s.Meldung,
                Status = s.Status switch
                {
                    PruefStatus.Bestanden => "bestanden",
                    // Solange die SVNR noch eingetippt wird, ist das kein Fehler, sondern "offen".
                    PruefStatus.Fehlgeschlagen when ergebnis.FormatFehler is FormatFehler.Leer or FormatFehler.ZuKurz => "offen",
                    PruefStatus.Fehlgeschlagen => "fehlgeschlagen",
                    _ => "offen"
                }
            }).ToList()
        };

        return Json(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
