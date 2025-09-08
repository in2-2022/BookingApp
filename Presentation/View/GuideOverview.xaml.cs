using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.View.GuideView;
using BookingApp.Views;

namespace BookingApp.View
{
    public partial class GuideOverview : Window
    {
        public User LoggedInUser { get; set; }

        public GuideOverview()
        {
            InitializeComponent();
        }

        public GuideOverview(User user)
        {
            LoggedInUser = user;
            InitializeComponent();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuideHomePage());
        }

        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourAdder());

        }

        private void LiveTour_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LiveTour();
        }

        private void TourReviewReport_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourReviews());  // koristi naziv tvoje XAML klase
        }
        
        private void TourCancellation_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourCancellation());
        }

        private void TourStatistics_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TourStatistics());
        }
        
        
}
}