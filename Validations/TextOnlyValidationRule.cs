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
                if (string.IsNullOrWhiteSpace(text))
                {
                    return ValidationResult.ValidResult; // prazno je OK
                }

                if (text.Any(char.IsDigit))
                {
                    return new ValidationResult(false, "Please enter only letters.");
                }

                return ValidationResult.ValidResult;
            }

            return new ValidationResult(false, "Please enter only letters.");

        }
    }
}