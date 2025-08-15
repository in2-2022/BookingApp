using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Presentation.View
{
    public partial class OwnerOverview : Window
    {
        private readonly User _user;

        public OwnerOverview(User user)
        {
            InitializeComponent();
            _user = user;

            // Učitaj početnu stranicu za vlasnika smeštaja
            MainContent.Navigate(new OwnerHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new OwnerHomePage());
        }

        
        private void AddAccommodation_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate (new AddAccommodationPage());
        }

        private void AllAccommodations_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new AllAccommodationsPage());
        }

        private void MyAccommodations_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new MyAccommodationsPage(_user));
        }

        private void RatingsFromGuests_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestFeedbackView(_user));
        }

        private void ReschedulingRequests_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new ReschedulingRequestsPage(_user));
        }
        
        /*private void GuestRating_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate (new GuestRatingForm(_user));
        }*/
    }
}