using System.ComponentModel.DataAnnotations;

namespace SvnrValidierungsTool.Validation;

/// <summary>
/// Eigene Validierungsregel (Custom Validation Attribute) für das Geburtsdatum.
/// Prüft beim Absenden des Formulars, ob das Datum im Format TT.MM.JJJJ vorliegt,
/// ein echtes Datum ist und nicht in der Zukunft liegt.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class GeburtsdatumAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Leere Eingaben werden vom [Required]-Attribut behandelt.
        if (value is null || (value is string s && string.IsNullOrWhiteSpace(s)))
            return ValidationResult.Success;

        return GeburtsdatumParser.TryParse(value as string, out _, out var fehlermeldung)
            ? ValidationResult.Success
            : new ValidationResult(fehlermeldung, [validationContext.MemberName!]);
    }
}
