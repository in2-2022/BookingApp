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

        private void ReportReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int reviewId)
            {
                _viewModel.ReportReview(reviewId);
                MessageBox.Show("Recenzija je označena kao nevalidna.", 
                    "Prijavljena recenzija", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);

                // Osveži prikaz
                _viewModel.TourReviews.Clear();
                _viewModel.ShowReviews();
            }
        }
    }
}