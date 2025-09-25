using System.Globalization;
using System.Windows.Controls;

namespace BookingApp.Validations;

public class AllFieldsValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        // Provera da li je vrednost prazna ili null
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult(false, "This field is required.");
        }
        else
        {
            return ValidationResult.ValidResult;
        }
    }
}