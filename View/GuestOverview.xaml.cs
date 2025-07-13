using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class GuestOverview : Window
    {
        public User LoggedInUser { get; set; }

        public GuestOverview(User user)
        {
            InitializeComponent();
            LoggedInUser = user;

            // Load home page by default
            MainContent.Navigate(new GuestHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestHomePage());
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var searchPage = new SearchAccommodationPage();
            searchPage.LoggedInUser = LoggedInUser;
            MainContent.Navigate(searchPage);
        }
    }
}
