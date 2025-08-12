using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.View
{
    public partial class GuestOverview : Window
    {
        public User LoggedInUser { get; set; }
        private AccommodationRepository _accommodationRepository;
        private OwnerRatingRepository _ownerRatingRepository = new OwnerRatingRepository();
        private ReservationRepository _reservationRepository = new ReservationRepository();

        public GuestOverview(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            _accommodationRepository=new AccommodationRepository();

            // Load home page by default
            MainContent.Navigate(new GuestHomePage());
        }

        private void HomeClick(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestHomePage());
        }

        private void ProfilePageClick(object sender, RoutedEventArgs e)
        {
            var _guestRatingService =  new GuestRatingService();
            var guestProfilePage = new GuestProfilePage(LoggedInUser, _guestRatingService);
            MainContent.Navigate(guestProfilePage);
        }

        private void SearchClick(object sender, RoutedEventArgs e)
        {
            var _accommodationService = new AccommodationService();
            var searchPage = new SearchAccommodationPage(LoggedInUser, _accommodationService);
            searchPage.LoggedInUser = LoggedInUser;
            MainContent.Navigate(searchPage);
        }

        private void MyBookingsClick(object sender, RoutedEventArgs e)
        {
            var _ownerRatingService = new OwnerRatingService();
            var _reservationService = new ReservationService();
            var _accommodationService = new AccommodationService();
            var bookingsPage = new GuestBookingPage(LoggedInUser, _ownerRatingService,  _reservationService,_accommodationService);
            bookingsPage.LoggedInUser = LoggedInUser;
            MainContent.Navigate(bookingsPage);
        }
    }
}
