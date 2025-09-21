using System.Windows;
using System.Windows.Controls;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View
{public partial class TouristOverview : Page
    {
        private readonly TouristOverviewViewModel _viewModel;
        
        private readonly User _currentUser;
       

        public TouristOverview(User currentUser)
        {
            InitializeComponent();
            
            _currentUser = currentUser;

            _viewModel = new TouristOverviewViewModel();

            // Povezivanje navigacije na AllToursPage
            _viewModel.NavigateToAllToursAction = () =>
            {
                // Navigacija unutar Frame-a
                var allToursPage = new AllToursPage();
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
                    var requestsPage = new MyRequestsPage(_currentUser.Id);
                    this.NavigationService?.Navigate(requestsPage);
                
            };
    
            // Navigacija na CompletedToursPage
            _viewModel.NavigateFeedbackAction = () =>
            {
                var completedPage = new CompletedToursPage(_currentUser.Id);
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
    }
}