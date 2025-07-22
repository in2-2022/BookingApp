using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;

namespace BookingApp.Presentation.View;

public partial class TouristOverview : Window
{
        private readonly User _user;

        public TouristOverview(User user)
        {
            InitializeComponent();
            _user = user;

            // Load home page by default
            MainContent.Navigate(new TouristHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TouristHomePage());
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new SearchTourPage());
        }

        
}