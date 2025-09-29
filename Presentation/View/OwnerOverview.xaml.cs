using System;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class OwnerOverview : Window
    {
        private readonly User _user;
        private readonly AccommodationService _accommodationService;
        

        ObservableCollection<Accommodation> myAccommodations;
        private ObservableCollection<Notification> notifications = new ObservableCollection<Notification>();


        public OwnerOverview(User user)
        {
            InitializeComponent();
            _user = user;
            _accommodationService = new AccommodationService();
            
            myAccommodations = new ObservableCollection<Accommodation>(_accommodationService.GetAll().Where(a => a.OwnerId == _user.Id));
            this.Focus();
            NotificationList.ItemsSource = notifications;

            // --- Hardkodovane notifikacije ---
            notifications.Add(new Notification
            {
                Message = "Add a new accommodation at Beach Resort",
                Action = () => 
                {
                    var addWindow = new AddAccommodationPage(_user,  myAccommodations);
                    addWindow.ShowDialog();
                }
            });

            notifications.Add(new Notification
            {
                Message = "Forum opened for your accommodation 'City Center Apartment'",
                Action = () => MessageBox.Show("Opening forum... (simulate)")
            });

            // --- Notifikacije iz baze (ocene gostiju) ---
            var reservationsPage = new MyReservationsPage(_user);
            var guestNotifications = reservationsPage.GetUnratedGuestNotifications();

            foreach (var n in guestNotifications)
            {
                n.Action = () =>
                {
                    MainContent.Navigate(new ReschedulingRequestsPage(_user));
                };
                notifications.Add(n);
            }

            UpdateNotificationDot();

            // Učitaj početnu stranicu za vlasnika smeštaja
            MainContent.Navigate(new MyAccommodationsPage(_user));
            
        }
        
        private void ThemeToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            // Dark theme
            Application.Current.Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(33, 33, 33));
            Application.Current.Resources["ForegroundBrush"] = new SolidColorBrush(Colors.White);
        }

        private void ThemeToggleButton_Unchecked(object sender, RoutedEventArgs e)
        {
            // Light theme
            Application.Current.Resources["BackgroundBrush"] = new SolidColorBrush(Colors.White);
            Application.Current.Resources["ForegroundBrush"] = new SolidColorBrush(Colors.Black);
        }


        private void Home_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new OwnerHomePage(_user));

        }

        /*private void Forums_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new ForumsPage());
        }*/

        /*
        private void AddAccommodation_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate (new AddAccommodationPage(_user));
        }*/

        private void MyAccommodations_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new MyAccommodationsPage(_user));
        }
/*
        private void AllAccommodations_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new AllAccommodationsPage());
        }
*/
        private void MyReservations_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new MyReservationsPage(_user));
        }

        private void RatingsFromGuests_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new GuestFeedbackView(_user));
        }

        private void ReschedulingRequests_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate(new ReschedulingRequestsPage(_user));
        }
        
        private void LogoutClick(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm log out",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                Window parentWindow = Window.GetWindow(this);
                var loginWindow = new SignInForm(); 
                loginWindow.Show();
                parentWindow.Close();
            }
            // Ako je izbrano No, ne radimo nista
        }
        
        /*private void GuestRating_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Navigate (new GuestRatingForm(_user));
        }*/
        
        private void ApplyTheme(string themeFile)
        {
            try
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri($"/BookingApp;component/Themes/{themeFile}", UriKind.Relative)
                };

                // Ukloni prethodnisa istim key-evima
                var existing = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null && (d.Source.OriginalString.EndsWith("LightTheme.xaml") || d.Source.OriginalString.EndsWith("DarkTheme.xaml")));

                if (existing != null)
                    Application.Current.Resources.MergedDictionaries.Remove(existing);

                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading theme: {ex.Message}");
            }
        }

        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            ApplyTheme("DarkTheme.xaml");
        }

        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            ApplyTheme("LightTheme.xaml");
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            HelpPanel.Visibility = Visibility.Visible;
        }

        private void CloseHelpPanel_Click(object sender, RoutedEventArgs e)
        {
            HelpPanel.Visibility = Visibility.Collapsed;
        }

// F1 prečica
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                HelpPanel.Visibility = Visibility.Visible;
                e.Handled = true;
            }
            else if (e.Key == Key.Escape && HelpPanel.Visibility == Visibility.Visible)
            {
                HelpPanel.Visibility = Visibility.Collapsed;
                e.Handled = true;
            }
            // CTRL + N → otvara AddAccommodationPage
            else if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
            {
                var addWindow = new AddAccommodationPage(_user, myAccommodations);
                addWindow.ShowDialog();
                e.Handled = true;
            }
            
            
            
        }

        

        private void UpdateNotificationDot()
        {
            NotificationDot.Visibility = notifications.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            NotificationPanel.Visibility = NotificationPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        }

        private void NotificationAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not Notification notification) return;

            notification.Action?.Invoke();   // Ovo otvara AddAccommodationPage
            notifications.Remove(notification); // uklanja notifikaciju iz liste
            UpdateNotificationDot();
        }

        
    }
}

public class Notification
{
    public string Message { get; set; }
    public Action Action { get; set; } // dugme akcija
}