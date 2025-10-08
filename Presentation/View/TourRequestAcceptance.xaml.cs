using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using BookingApp.ViewModels;

namespace BookingApp.View.GuideView
{
    public partial class TourRequestAcceptance : Page
    {
        private TourRequestAcceptanceViewModel _viewModel;

        public TourRequestAcceptance()
        {
            InitializeComponent();
            _viewModel = new TourRequestAcceptanceViewModel();
            DataContext = _viewModel;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
        }
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Visibility.Collapsed;
            
            if (value is string str && string.IsNullOrWhiteSpace(str))
                return Visibility.Collapsed;

            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}