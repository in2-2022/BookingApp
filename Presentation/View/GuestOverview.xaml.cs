using System;
using System.ComponentModel;
using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Presentation.View;
using BookingApp.Presentation.ViewModel;
using PdfSharp.Fonts;

namespace BookingApp.Presentation.View
{
    public partial class GuestOverview : Window, INotifyPropertyChanged
    {
        public User LoggedInUser { get; set; }
        public NavigationService _navigationService { get; set; }
        public GuestOverviewViewModel OverviewViewModel { get; set; }
        public static Frame MainFrameInstance;
        public static GuestOverviewViewModel OverviewVMInstance;  
        public GuestOverview(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            
            OverviewViewModel = new GuestOverviewViewModel(LoggedInUser.Id);
            _navigationService = MainContent.NavigationService;
            DataContext = OverviewViewModel;
            MainFrameInstance = MainContent;
            OverviewVMInstance = OverviewViewModel;  
            GlobalFontSettings.FontResolver = new MyFontGuest();


            // Load home page by default
            MainContent.Navigate(new GuestHomePage(LoggedInUser));
            this.Loaded += GuestOverviewLoaded;  //loadujemo guest overview i ako ima neprocitanih poruka, izadje pop up
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            if (_navigationService.CanGoBack)
            {
                _navigationService.GoBack();
            }
        }
        
        private void DemoClick(object sender, RoutedEventArgs e)
        {
            if (MainContent.Content is BookingPage bookingPage)
            {
                bookingPage.StartDemoFromOverview();
            } else if (MainContent.Content is SearchAccommodationPage searchAccommodationPage)
            {
                searchAccommodationPage.StartDemoFromOverview();
            }else if (MainContent.Content is CreateForumPage createForumPage)
            {
                createForumPage.StartDemoFromOverview();
            }
            else
            {
                MessageBox.Show("There is no demo for this page, sorry.", "Demo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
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
                        var notificationsPage = new GuestNotificationsPage(LoggedInUser.Id);
                        MainFrameInstance.Navigate(notificationsPage);
                    }
                }
            }));
        }

        private void HomeClick(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestHomePage(LoggedInUser));
        }

        private void ProfilePageClick(object sender, RoutedEventArgs e)
        {
            var guestProfilePage = new GuestProfilePage(LoggedInUser);
            MainContent.Navigate(guestProfilePage);
        }

        private void SearchClick(object sender, RoutedEventArgs e)
        {
            var searchPage = new SearchAccommodationPage(LoggedInUser);
            searchPage.LoggedInUser = LoggedInUser;
            MainContent.Navigate(searchPage);
        }

        private void MyBookingsClick(object sender, RoutedEventArgs e)
        {
            var bookingsPage = new GuestBookingsPage(LoggedInUser);
            MainContent.Navigate(bookingsPage);
        }

        private void MyRequestsClick(object sender, RoutedEventArgs e)
        {
            var myRequestsPage = new GuestRequestsPage(LoggedInUser);
            MainContent.Navigate(myRequestsPage);
        }

        private void ForumsClick(object sender, RoutedEventArgs e)
        {
            var forumsPage = new ForumsPage(LoggedInUser);
            MainContent.Navigate(forumsPage);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
