using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace BookingApp.Validations
{
    public class TextOnlyValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is string text)
            {
                // da li sadrzi samo slova
                if (string.IsNullOrWhiteSpace(text) || text.Any(char.IsDigit))
                {
                    return new ValidationResult(false, "Please enter only letters.");
                }
                else
                {
                    return ValidationResult.ValidResult;
                }
            }
            else
            {
                return new ValidationResult(false, "Please enter only letters.");
            }
        }
    }
}