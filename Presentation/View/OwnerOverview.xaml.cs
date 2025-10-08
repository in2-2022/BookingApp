using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Domain.Model;

namespace BookingApp.Presentation.View
{
    public partial class OwnerOverview : Window
    {
        private readonly User _user;
        private readonly AccommodationService _accommodationService;
        private readonly OwnerNotificationService _ownerNotificationService;

        private ObservableCollection<Accommodation> myAccommodations;
        private ObservableCollection<OwnerNotification> ownerNotifications = new ObservableCollection<OwnerNotification>();
        private readonly Dictionary<int, Action> _notificationActions = new();

        
        public OwnerOverview(User user)
        {
            InitializeComponent();
            _user = user;
            _accommodationService = new AccommodationService();
            _ownerNotificationService = new OwnerNotificationService();

            myAccommodations = new ObservableCollection<Accommodation>(
                _accommodationService.GetAll().Where(a => a.OwnerId == _user.Id)
            );

            NotificationList.ItemsSource = ownerNotifications;

            LoadOwnerNotifications();
            UpdateNotificationDot();

            // Startna stranica
            MainContent.Navigate(new MyAccommodationsPage(_user));
        }

        #region Notifications
        private void LoadOwnerNotifications()
        {
            ownerNotifications.Clear();

            // Notifikacije za ocenjivanje gostiju
            var reservationsPage = new MyReservationsPage(_user);
            var owNotifications = reservationsPage.GetUnratedGuestNotifications();

            foreach (var gn in owNotifications)
            {
                AddOwnerNotification(gn.Text, () => MainContent.Navigate(new MyReservationsPage(_user)));
            }

            // TODO: Dodaj ovde obaveštenja sa baze ako postoji _ownerNotificationService
            // var dbNotifications = _ownerNotificationService.GetNotificationsForOwner(_user.Id);
            // foreach (var n in dbNotifications)
            //     ownerNotifications.Add(n);
        }

        private void AddOwnerNotification(string message, Action action)
        {
            var newNotif = new OwnerNotification
            {
                Id = _ownerNotificationService.GetNextId(),
                OwnerId = _user.Id,
                Text = message,
                RecievedAt = DateTime.Now,
                IsRead = false
            };

            ownerNotifications.Add(newNotif);

            // Povezivanje akcije sa prikazom (ako želiš, može se čuvati akcija u Dictionary)
            _notificationActions[newNotif.Id] = action;
        }

        private void UpdateNotificationDot() =>
            NotificationDot.Visibility = ownerNotifications.Any(n => !n.IsRead) ? Visibility.Visible : Visibility.Collapsed;

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            NotificationPanel.Visibility = NotificationPanel.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void NotificationAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not OwnerNotification notification)
                return;

            // Pokušaj da pronađeš akciju za tu notifikaciju
            if (_notificationActions.TryGetValue(notification.Id, out var action))
            {
                action?.Invoke();
                _notificationActions.Remove(notification.Id); // opciono, ako želiš da se izvrši samo jednom
            }

            ownerNotifications.Remove(notification);
            UpdateNotificationDot();
            NotificationPanel.Visibility = Visibility.Collapsed;
        }

        #endregion

        #region Navigation Handlers
        private void Forums_Click(object sender, RoutedEventArgs e) => NavigateTo(() => new OwnerForumsPage(_user));
        private void MyAccommodations_Click(object sender, RoutedEventArgs e) => NavigateTo(() => new MyAccommodationsPage(_user));
        private void MyReservations_Click(object sender, RoutedEventArgs e) => NavigateTo(() => new MyReservationsPage(_user));
        private void RatingsFromGuests_Click(object sender, RoutedEventArgs e) => NavigateTo(() => new GuestFeedbackView(_user));
        private void ReschedulingRequests_Click(object sender, RoutedEventArgs e) => NavigateTo(() => new ReschedulingRequestsPage(_user));

        private void NavigateTo(Func<Page> pageFactory) => MainContent.Navigate(pageFactory());
        #endregion

        #region Theme
        private void ThemeToggle_Checked(object sender, RoutedEventArgs e) => ApplyTheme("DarkTheme.xaml");
        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e) => ApplyTheme("LightTheme.xaml");

        private void ApplyTheme(string themeFile)
        {
            try
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri($"/BookingApp;component/Themes/{themeFile}", UriKind.Relative)
                };

                var existing = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null &&
                                         (d.Source.OriginalString.EndsWith("LightTheme.xaml") ||
                                          d.Source.OriginalString.EndsWith("DarkTheme.xaml")));

                if (existing != null)
                    Application.Current.Resources.MergedDictionaries.Remove(existing);

                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading theme: {ex.Message}");
            }
        }
        #endregion

        #region Help Panel
        private void HelpButton_Click(object sender, RoutedEventArgs e) => ShowHelpPanel();
        private void CloseHelpPanel_Click(object sender, RoutedEventArgs e) => CloseHelpPanel();

        private void ShowHelpPanel() => HelpPanel.Visibility = Visibility.Visible;
        private void CloseHelpPanel() => HelpPanel.Visibility = Visibility.Collapsed;
        #endregion

        #region Logout
        private void LogoutClick(object sender, RoutedEventArgs e)
        {
            if (!ConfirmLogout()) return;

            var loginWindow = new SignInForm();
            loginWindow.Show();
            CloseWindow();
        }

        private bool ConfirmLogout() =>
            MessageBox.Show("Are you sure you want to log out?", "Confirm log out",
                            MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        private void CloseWindow() => Window.GetWindow(this)?.Close();
        #endregion
    }
}
