using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TouristOverview : Window
{
        private readonly User _loggedInUser; // trenutno ulogovani korisnik
        private readonly TourService _tourService;
        
        //private readonly User _user;
        
        //public User LoggedInUser { get; set; }
        
        private TourRepository _tourRepository;
    
        private TourReservationRepository _reservationRepository = new TourReservationRepository();


        public TouristOverview(User user)
        {
            InitializeComponent();
            _loggedInUser = user;
            
            _tourService = new TourService();

            // Load home page by default
            MainContent.Navigate(new TouristHomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new TouristHomePage());
        }
        
        private void TouristProfilePageClick(object sender, RoutedEventArgs e)
        {
            
            var touristProfilePage = new TouristProfilePage(_loggedInUser);
            MainContent.Navigate(touristProfilePage);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {

            var _tourService = new TourService();
            var searchPage = new SearchTourPage();
            searchPage.LoggedInUser = _loggedInUser;
            MainContent.Navigate(searchPage);
        }
        
        private void CompletedTours_Click(object sender, RoutedEventArgs e)
        {
            CompletedToursPage completedToursPage = new CompletedToursPage(_loggedInUser.Id);
            MainContent.Navigate(completedToursPage);
        }
        
        private void ActiveTours_Click(object sender, RoutedEventArgs e)
        {
            // Navigacija ka stranici ActiveToursPage
            ActiveToursPage activeToursPage = new ActiveToursPage(_loggedInUser.Id);
            MainContent.Navigate(activeToursPage);
        }
        
        private void MyRequests_Click(object sender, RoutedEventArgs e)
        {
            // Navigacija ka stranici myRequestsPage
            MyRequestsPage myRequestsPage = new MyRequestsPage(_loggedInUser.Id);
            MainContent.Navigate(myRequestsPage);
        }
        
        private void RequestStatistics_Click(object sender, RoutedEventArgs e)
        {
            var statisticsPage = new RequestStatisticsPage(_loggedInUser.Id);
            MainContent.Navigate(statisticsPage);
        }
        
        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            var notificationsPage = new TouristNotificationsPage(_loggedInUser.Id);
            MainContent.Navigate(notificationsPage);
        }
        
        private void ComplexRequests_Click(object sender, RoutedEventArgs e)
        {
            var complexRequestsPage = new ComplexRequestsPage(_loggedInUser.Id);
            MainContent.Navigate(complexRequestsPage);
        }



        
}