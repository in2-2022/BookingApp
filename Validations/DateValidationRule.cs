using System;
using System.Globalization;
using System.Windows.Controls;

namespace BookingApp.Validations;

public class DateValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value is DateTime selectedDate)
        {
            if (selectedDate < DateTime.Today)
            {
                return new ValidationResult(false, "Please select a future date.");
            }
        }

        return ValidationResult.ValidResult;
    }
}