using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;
public partial class AllToursPage : Page
{
    private readonly AllToursPageViewModel _viewModel;
    private readonly User _currentUser;

    public AllToursPage(User currentUser)
    {
        InitializeComponent();

        _currentUser = currentUser; // Inicijalizuj polje
        
        _viewModel = new AllToursPageViewModel();
        
        // Back dugme
        _viewModel.GoBackAction = () =>
        {
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        };

        // Book This Tour dugme
        _viewModel.BookTourAction = tour =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new TourBooking(tour));
        };
        
        // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
        _viewModel.NavigateNotificationsAction = () =>
        {
            var notificationsPage = new TourNotificationPage();
            this.NavigationService?.Navigate(notificationsPage);
        };
        
        // Search dugme
        _viewModel.NavigateSearchAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new TouristOverview(_currentUser));
        };

        // Reservations dugme
        _viewModel.NavigateReservationsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new AllReservationsPage(_currentUser.Id));
        };

        // Feedback dugme
        _viewModel.NavigateFeedbackAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new CompletedToursPage(_currentUser));
        };

        // Requests dugme
        _viewModel.NavigateRequestsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new MyRequestsPage(_currentUser.Id));
        };
        
        DataContext = _viewModel;
    }
}