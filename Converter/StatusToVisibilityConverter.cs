using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BookingApp.Presentation.Converters
{
    public class StatusToVisibilityConverter : IValueConverter
    {
        //value = Status iz viewmodela
        // parameter = string koji prosleđuješ u XAML (npr. "OnHold", "Accepted", "Denied")
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return Visibility.Collapsed;

            string status = value.ToString();
            string targetStatus = parameter.ToString();

            return status.Equals(targetStatus, StringComparison.OrdinalIgnoreCase) 
                ? Visibility.Visible 
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}