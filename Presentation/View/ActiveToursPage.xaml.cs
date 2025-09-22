using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;
using DTO = BookingApp.Services.Dtos;


namespace BookingApp.Presentation.View;

public partial class ActiveToursPage : Page
{
    private readonly ActiveToursPageViewModel _viewModel;
    private readonly User _currentUser;
    public ActiveToursPage(User currentUser)
    {
        InitializeComponent();
        
        _currentUser = currentUser;
        
        _viewModel = new ActiveToursPageViewModel();

        // Back dugme 
        _viewModel.BackAction = () =>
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

        DataContext = _viewModel;

    }
}