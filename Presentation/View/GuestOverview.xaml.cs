using System;
using System.ComponentModel;
using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Presentation.View;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class GuestOverview : Window, INotifyPropertyChanged
    {
        public User LoggedInUser { get; set; }
        private AccommodationRepository _accommodationRepository;
        private OwnerRatingRepository _ownerRatingRepository = new OwnerRatingRepository();
        private ReservationRepository _reservationRepository = new ReservationRepository();
        public GuestOverviewViewModel OverviewViewModel { get; set; }
        private readonly GuestNotificationService _guestNotificationService = new GuestNotificationService();
        public static Frame MainFrameInstance;
        public static GuestOverviewViewModel OverviewVMInstance;  
     
        public GuestOverview(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            _accommodationRepository=new AccommodationRepository();
            
            OverviewViewModel = new GuestOverviewViewModel(LoggedInUser.Id, new GuestNotificationService());
            DataContext = OverviewViewModel;
            MainFrameInstance = MainContent;
            OverviewVMInstance = OverviewViewModel;  

            // Load home page by default
            MainContent.Navigate(new GuestHomePage());
            this.Loaded += GuestOverviewLoaded;  //loadujemo guest overview i ako ima neprocitanih poruka, izadje pop up
        }
        private void GuestOverviewLoaded(object sender, RoutedEventArgs e)
        {
            // Proveri broj neprocitanih notifikacija
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (OverviewViewModel.UnreadCount > 0)
                {
                    var result = MessageBox.Show(
                        $"You have {OverviewViewModel.UnreadCount} unread notification(s). Do you want to view them now?",
                        "Unread Notifications",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        // Navigiraj direktno na notifications page
                        var notificationsPage = new GuestNotificationsPage(LoggedInUser.Id, new GuestNotificationService());
                        MainFrameInstance.Navigate(notificationsPage);
                    }
                }
            }));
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
            var _guestReschedulingRequestService = new ReschedulingRequestService();
            var bookingsPage = new GuestBookingPage(LoggedInUser, _ownerRatingService,  _reservationService,_accommodationService, _guestReschedulingRequestService);
            //bookingsPage.LoggedInUser = LoggedInUser;
            MainContent.Navigate(bookingsPage);
        }

        private void MyRequestsClick(object sender, RoutedEventArgs e)
        {
            var _guestReschedulingRequestService = new ReschedulingRequestService();
            var myRequestsPage = new GuestRequestsPage(LoggedInUser, _guestReschedulingRequestService);
            MainContent.Navigate(myRequestsPage);
        }
        

        
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
