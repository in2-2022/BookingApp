using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class RatingToStarsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int rating = System.Convert.ToInt32(value);
            var stars = new List<string>();
            for (int i = 1; i <= 5; i++)
                stars.Add(i <= rating ? "★" : "☆");
            return stars;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}