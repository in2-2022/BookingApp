using System;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class BoolToOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool canReport)
                return canReport ? 1.0 : 0.5; // aktivno ili posivljeno dugme

            return 1.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}