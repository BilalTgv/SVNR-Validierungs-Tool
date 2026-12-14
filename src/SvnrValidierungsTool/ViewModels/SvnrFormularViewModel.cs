using System.ComponentModel.DataAnnotations;
using SvnrValidierungsTool.Validation;

namespace SvnrValidierungsTool.ViewModels;

/// <summary>
/// Daten des Eingabeformulars auf der Startseite.
/// </summary>
public class SvnrFormularViewModel
{
    [Display(Name = "Sozialversicherungsnummer")]
    [Required(ErrorMessage = "Bitte eine Sozialversicherungsnummer eingeben.")]
    [MaxLength(20, ErrorMessage = "Die Eingabe ist zu lang.")]
    public string? Svnr { get; set; }

    [Display(Name = "Geburtsdatum")]
    [Required(ErrorMessage = "Bitte ein Geburtsdatum eingeben.")]
    [Geburtsdatum]
    public string? Geburtsdatum { get; set; }
}
