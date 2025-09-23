using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.Model;
using BookingApp.Presentation.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{
    public partial class TouristOverview : Page
    {
        private readonly TouristOverviewViewModel _viewModel;

        private readonly User _currentUser;


        public TouristOverview(User currentUser)
        {
            InitializeComponent();
            
            VirtualKeyboard.EnterPressed += (s, e) =>
            {
                HideKeyboard(); // koristi tvoju metodu da sakrije tastaturu
            };

            /*KeyboardHelper.AttachVirtualKeyboard(
                this, 
                VirtualKeyboard, 
                MainGrid, 
                BottomNavigationBar
            );*/

            RegisterTextBox(CountryTextBox);
            RegisterTextBox(CityTextBox);
            RegisterTextBox(LanguageTextBox);
            RegisterTextBox(NumberOfPeopleTextBox);
            RegisterTextBox(DurationTextBox);

            // Klik na prazno mesto sakriva tastaturu
            MainGrid.PreviewMouseDown += MainGrid_PreviewMouseDown;

            
            _currentUser = currentUser;

            _viewModel = new TouristOverviewViewModel();

            // Povezivanje navigacije na AllToursPage
            _viewModel.NavigateToAllToursAction = () =>
            {
                // Navigacija unutar Frame-a
                var allToursPage = new AllToursPage(_currentUser);
                this.NavigationService?.Navigate(allToursPage);

            };

            // --- Navigacija na SearchedToursPage ---
            _viewModel.NavigateToSearchedToursAction = (parameters) =>
            {
                var searchedPage = new SearchedToursPage(
                    parameters.Country,
                    parameters.City,
                    parameters.Language,
                    parameters.NumberOfPeople,
                    parameters.Duration
                );
                this.NavigationService?.Navigate(searchedPage);
            };

            // --- NAVIGACIJA NA MYREQUESTSPAGE ---
            _viewModel.NavigateRequestsAction = () =>
            {
                var requestsPage = new MyRequestsPage(_currentUser);
                this.NavigationService?.Navigate(requestsPage);

            };

            // Navigacija na CompletedToursPage
            _viewModel.NavigateFeedbackAction = () =>
            {
                var completedPage = new CompletedToursPage(_currentUser);
                this.NavigationService?.Navigate(completedPage);
            };

            // --- NAVIGACIJA NA ALLRESERVATIONSPAGE ---
            _viewModel.NavigateReservationsAction = () =>
            {
                var reservationsPage = new AllReservationsPage(_currentUser.Id);
                this.NavigationService?.Navigate(reservationsPage);
            };

            // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
            _viewModel.NavigateNotificationsAction = () =>
            {
                var notificationsPage = new TourNotificationPage();
                this.NavigationService?.Navigate(notificationsPage);
            };



            DataContext = _viewModel;
            
     
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb)
            {
                VirtualKeyboard.TargetTextBox = tb;
                VirtualKeyboard.Visibility = Visibility.Visible;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            // Tastatura ostaje vidljiva ako fokus ide na tastaturu
            if (!VirtualKeyboard.IsKeyboardFocusWithin)
                VirtualKeyboard.Visibility = Visibility.Collapsed;
        }

        private void RegisterTextBox(TextBox tb)
        {
            tb.GotFocus += (s, e) =>
            {
                ShowKeyboard(tb);
            };

            /*tb.LostFocus += (s, e) =>
            {
                // Ako fokus nije otišao na tastaturu, sakrij je
                if (!VirtualKeyboard.IsKeyboardFocusedOrChild())
                {
                    HideKeyboard();
                }
            };*/
        }

        private void ShowKeyboard(TextBox tb)
        {
            VirtualKeyboard.TargetTextBox = tb;
            VirtualKeyboard.Visibility = Visibility.Visible;
            BottomNavigationBar.Visibility = Visibility.Collapsed;

            // Fokus na tastaturi da ne izgubi fokus
            VirtualKeyboard.Focus();
        }

        public void HideKeyboard()
        {
            VirtualKeyboard.Visibility = Visibility.Collapsed;
            BottomNavigationBar.Visibility = Visibility.Visible; // vrati navigation bar
        }



    private void MainGrid_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        // Ako klik nije na TextBox ili tastaturu, sakrij tastaturu
        var clickedElement = e.OriginalSource as DependencyObject;
        if (!IsClickInsideTextBoxOrKeyboard(clickedElement))
        {
            HideKeyboard();
        }
    }

    private bool IsClickInsideTextBoxOrKeyboard(DependencyObject obj)
    {
        while (obj != null)
        {
            if (obj == CountryTextBox || obj == CityTextBox || obj == LanguageTextBox ||
                obj == NumberOfPeopleTextBox || obj == DurationTextBox)
                return true;

            if (obj == VirtualKeyboard || IsChildOfVirtualKeyboard(obj))
                return true;

            obj = VisualTreeHelper.GetParent(obj);
        }
        return false;
    }

    private bool IsChildOfVirtualKeyboard(DependencyObject obj)
    {
        while (obj != null)
        {
            if (obj == VirtualKeyboard) return true;
            obj = VisualTreeHelper.GetParent(obj);
        }
        return false;
    }
}

        // Extension metoda za proveru fokusa tastature i njenih child kontrola
       /* public static class FocusExtensions
        {
            public static bool IsKeyboardFocusedOrChild(this UIElement element)
            {
                if (element.IsKeyboardFocused) return true;

                if (element is Panel panel)
                {
                    foreach (UIElement child in panel.Children)
                    {
                        if (child.IsKeyboardFocusedOrChild()) return true;
                    }
                }
                else if (element is ContentControl contentControl)
                {
                    if (contentControl.Content is UIElement child && child.IsKeyboardFocusedOrChild())
                        return true;
                }

                return false;
            }
        }*/

    }

    
