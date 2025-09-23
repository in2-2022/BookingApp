using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;
public partial class MyRequestsPage : Page
{
    private readonly User _currentUser;
    public MyRequestsPage(User currentUser)
    {
        InitializeComponent();
        
        _currentUser = currentUser;
        
        /*var mainWindow = Application.Current.MainWindow as MainWindow;
        touristId = mainWindow?.CurrentUser?.Id ?? 0;
*/
        var vm = new MyRequestsPageViewModel(_currentUser.Id);

        // Delegat za navigaciju na CreateTourRequestPage
        vm.NavigateToCreateRequest = () =>
        {
            var createPage = new CreateTourRequestPage(_currentUser);
            this.NavigationService?.Navigate(createPage);
        };

        // Delegat za back (ako želiš da imaš dugme za povratak)
        vm.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };
        
        // Delegat za navigaciju na TourStatisticsPage
        vm.NavigateToStatisticsAction = () =>
        {
            var statsPage = new TourStatisticsPage();       //touristId
            this.NavigationService?.Navigate(statsPage);
        };
        
        vm.NavigateToComplexTourPage = (complexRequest) =>
        {
            var page = new ComplexTourRequestPage(complexRequest, _currentUser.Id);
            this.NavigationService?.Navigate(page);
        };
        
        // Search dugme
        vm.NavigateSearchAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new TouristOverview(_currentUser));
        };

        // Reservations dugme
        vm.NavigateReservationsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new AllReservationsPage(_currentUser.Id));
        };

        // Feedback dugme
        vm.NavigateFeedbackAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new CompletedToursPage(_currentUser));
        };

        // Requests dugme
        vm.NavigateRequestsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new MyRequestsPage(_currentUser));
        };

        DataContext = vm;
    }
}