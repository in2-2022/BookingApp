using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;
public partial class AllReservationsPage : Page
    {
        private readonly AllReservationsPageViewModel _viewModel;
        private readonly User _currentUser;

        public AllReservationsPage(int userId)
        {
            InitializeComponent();

            // Pretpostavljamo da imaš neku metodu za dohvat User objekta na osnovu userId
            _currentUser = GetUserById(userId);

            _viewModel = new AllReservationsPageViewModel(_currentUser);

            // --- NAVIGACIJA: Back ---
            _viewModel.NavigateBackAction = () =>
            {
                if (this.NavigationService?.CanGoBack == true)
                    this.NavigationService.GoBack();
            };

            // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
            _viewModel.NavigateNotificationsAction = () =>
            {
                var notificationsPage = new TourNotificationPage();
                this.NavigationService?.Navigate(notificationsPage);
            };

            // --- NAVIGACIJA: Make Reservation ---
            _viewModel.NavigateMakeReservationAction = () =>
            {
                var makeReservationPage = new CreateTourRequestPage(_currentUser.Id);
                this.NavigationService?.Navigate(makeReservationPage);
            };

            // --- GENERISANJE IZVEŠTAJA (PDF) ---
            /*_viewModel.GenerateReportAction = () =>
            {
                MessageBox.Show("PDF report generated successfully!", "Report",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                // Ovde kasnije možeš ubaciti pravu implementaciju generisanja PDF-a
            };*/
            
            // --- NOVO: Navigacija na ActiveToursPage ---
            _viewModel.NavigateActiveToursAction = () =>
            {
                var activeToursPage = new ActiveToursPage(_currentUser.Id);
                this.NavigationService?.Navigate(activeToursPage);
            };

            // --- BOTTOM NAVIGATION ---
            _viewModel.NavigateSearchAction = () =>
            {
                var searchPage = new TouristOverview(_currentUser);
                this.NavigationService?.Navigate(searchPage);
            };

            _viewModel.NavigateReservationsAction = () =>
            {
                // Sam si već na ovoj stranici, ali možeš ostaviti radi konzistentnosti
                var reservationsPage = new AllReservationsPage(_currentUser.Id);
                this.NavigationService?.Navigate(reservationsPage);
            };

            _viewModel.NavigateFeedbackAction = () =>
            {
                var completedPage = new CompletedToursPage(_currentUser.Id);
                this.NavigationService?.Navigate(completedPage);
            };

            _viewModel.NavigateRequestsAction = () =>
            {
                var requestsPage = new MyRequestsPage(_currentUser.Id);
                this.NavigationService?.Navigate(requestsPage);
            };

            DataContext = _viewModel;
        }

        // Dummy metoda – prilagodi svojoj implementaciji
        private User GetUserById(int userId)
        {
            // Možeš dohvatiti korisnika iz baze, repozitorijuma ili memorije
            return new User { Id = userId, Username = "Tourist" };
        }
    }

