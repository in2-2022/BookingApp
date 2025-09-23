using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using PdfSharp.Fonts;

namespace BookingApp.Presentation.View
{
    public partial class GuestOverview : Window
    {
        public static Frame MainFrameInstance;
        public static GuestOverviewViewModel OverviewVMInstance;  
        public GuestOverviewViewModel OverviewViewModel { get; set; }
        public User LoggedInUser { get; set; }
        public GuestOverview(User user)
        {
            InitializeComponent();
            LoggedInUser = user;

            OverviewViewModel= new GuestOverviewViewModel(user)
            {
                MainFrame = MainContent
            };
            OverviewVMInstance = OverviewViewModel;  
            DataContext = OverviewViewModel;
            MainFrameInstance = MainContent;
            GlobalFontSettings.FontResolver = new MyFontGuest();

            // Load home page by default
            MainContent.Navigate(new GuestHomePage(user));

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
                        var notificationsPage = new GuestNotificationsPage(LoggedInUser.Id);
                        MainFrameInstance.Navigate(notificationsPage);
                    }
                }
            }));
        }
    }
}