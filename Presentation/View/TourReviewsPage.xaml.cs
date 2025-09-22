using System;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.GuideView
{
    public partial class TourReviews : Page
    {
        private readonly TourReviewsViewModel _viewModel;

        public TourReviews()
        {
            InitializeComponent();
            _viewModel = new TourReviewsViewModel();
            DataContext = _viewModel;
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
        private void ReportReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int reviewId)
            {
                _viewModel.ReportReview(reviewId);
                MessageBox.Show("Recenzija je označena kao nevalidna.", 
                    "Prijavljena recenzija", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);

                _viewModel.ShowReviews();
            }
        }
    }
}