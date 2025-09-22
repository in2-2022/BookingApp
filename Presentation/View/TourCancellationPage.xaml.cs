using System;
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

        private void OpenTutorials(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://youtube.com/playlist?list=PL0Oq4BTV501mAYskOnWsx9zDx84lyrrcH&si=RuDtkXF6OgsRp051",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open tutorials: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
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