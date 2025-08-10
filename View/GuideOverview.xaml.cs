using System.Windows;
using BookingApp.Model;

namespace BookingApp.View
{
    public partial class GuideOverview : Window
    {
        private readonly User _user;

        public GuideOverview(User user)
        {
            InitializeComponent();
            _user = user;

            // Load home page by default
            MainContent.Navigate(new GuideHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuideHomePage());
        }
        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            var tourAdder = new TourAdder();
            tourAdder.Show();
        }


    }
}
