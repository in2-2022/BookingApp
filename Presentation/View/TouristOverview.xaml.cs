using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TouristOverview : Window
{
        private readonly User _user;
        
        public User LoggedInUser { get; set; }
        
        private TourRepository _tourRepository;
    
        private TourReservationRepository _reservationRepository = new TourReservationRepository();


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
           //MainContent.Navigate(new SearchTourPage());
            
            
            var _tourService = new TourService();
            //var searchPage = new SearchTourPage(_user, _tourService);
            var searchPage = new SearchTourPage();
            searchPage.LoggedInUser = _user;
            MainContent.Navigate(searchPage);
        }

        
}