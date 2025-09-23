using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestOverviewViewModel : BaseViewModel
    {
        private readonly int _guestId;
        private readonly GuestNotificationService _notificationService;

        public User LoggedInUser { get; }

        // Navigation target Frame (proksi)
        public Frame MainFrame { get; set; }

        public int UnreadCount => _notificationService.GetUnreadCount(_guestId);

        // Commands
        public ICommand HomeCommand { get; }
        public ICommand ProfileCommand { get; }
        public ICommand SearchAccommodationCommand { get; }
        public ICommand MyBookingsCommand { get; }
        public ICommand MyRequestsCommand { get; }
        public ICommand ForumsCommand { get; }
        public ICommand OpenNotificationsCommand { get; }
        public ICommand DemoCommand { get; }
        public ICommand BackCommand { get; }

        public GuestOverviewViewModel(User user)
        {
            LoggedInUser = user;
            _guestId = user.Id;
            _notificationService = new GuestNotificationService();

            HomeCommand = new RelayCommand(_ => NavigateTo(new GuestHomePage(LoggedInUser)));
            ProfileCommand = new RelayCommand(_ => NavigateTo(new GuestProfilePage(LoggedInUser)));
            SearchAccommodationCommand = new RelayCommand(_ => NavigateTo(new SearchAccommodationPage(LoggedInUser)));
            MyBookingsCommand = new RelayCommand(_ => NavigateTo(new GuestBookingsPage(LoggedInUser)));
            MyRequestsCommand = new RelayCommand(_ => NavigateTo(new GuestRequestsPage(LoggedInUser)));
            ForumsCommand = new RelayCommand(_ => NavigateTo(new ForumsPage(LoggedInUser)));
            OpenNotificationsCommand = new RelayCommand(_ => OpenNotifications());
            DemoCommand = new RelayCommand(_ => StartDemo());
            BackCommand = new RelayCommand(_ => NavigateBack());
        }

        private void NavigateTo(Page page)
        {
            MainFrame?.Navigate(page);
            RefreshUnreadCount();
        }

        private void NavigateBack()
        {
            if (MainFrame?.NavigationService.CanGoBack == true)
                MainFrame.NavigationService.GoBack();
        }

        private void OpenNotifications()
        {
            NavigateTo(new GuestNotificationsPage(_guestId));
        }

        private void StartDemo()
        {
            if (MainFrame?.Content is BookingPage bookingPage)
                bookingPage.StartDemoFromOverview();
            else if (MainFrame?.Content is SearchAccommodationPage searchPage)
                searchPage.StartDemoFromOverview();
            else if (MainFrame?.Content is CreateForumPage forumPage)
                forumPage.StartDemoFromOverview();
            else
                MessageBox.Show("There is no demo for this page.", "Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void CheckUnreadNotifications()
        {
            if (UnreadCount > 0)
            {
                var result = MessageBox.Show(
                    $"You have {UnreadCount} unread notification(s). Do you want to view them now?",
                    "Unread Notifications",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information
                );

                if (result == MessageBoxResult.Yes)
                    OpenNotifications();
            }
        }

        public void RefreshUnreadCount()
        {
            OnPropertyChanged(nameof(UnreadCount));
        }
    }
}
