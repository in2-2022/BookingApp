using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class GuestOverview : Window
    {
        private readonly User _user;

        public GuestOverview(User user)
        {
            InitializeComponent();
            _user = user;

            // Load home page by default
            MainContent.Navigate(new GuestHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestHomePage());
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new SearchAccommodationPage());
        }
    }
}
