using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CompletedToursPage : Page
{
    private readonly CompletedToursPageViewModel _viewModel;
    private readonly User _currentUser;
    
    public CompletedToursPage(User currentUser)
    {
        InitializeComponent();

        _currentUser = currentUser; // Inicijalizuj polje
        
        _viewModel = new CompletedToursPageViewModel(_currentUser.Id);

        // Poveži navigaciju iz VM sa NavigationService od Page-a
        _viewModel.NavigateToReviewForm = tour =>
        {
            var reviewForm = new TourReviewForm(tour.Id, _currentUser.Id);
            this.NavigationService?.Navigate(reviewForm);
        };

        _viewModel.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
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
        
        // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
        _viewModel.NavigateNotificationsAction = () =>
        {
            var notificationsPage = new TourNotificationPage();
            this.NavigationService?.Navigate(notificationsPage);
        };

        DataContext = _viewModel;
    }
}