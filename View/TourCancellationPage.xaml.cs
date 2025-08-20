using BookingApp.Model;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.GuideView
{
    public partial class TourCancellation : Page
    {
        private readonly TourCancellationViewModel _viewModel;

        public TourCancellation()
        {
            InitializeComponent();  // <-- prvo ovo
            _viewModel = new TourCancellationViewModel();
            this.DataContext = _viewModel;
        }

        private void CancelTour(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is TourTracking tour)
            {
                _viewModel.CancelTour(tour);
            }
        }
    }
}