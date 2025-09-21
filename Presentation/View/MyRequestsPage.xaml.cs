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
    public MyRequestsPage(int touristId)
    {
        InitializeComponent();
        
        /*var mainWindow = Application.Current.MainWindow as MainWindow;
        touristId = mainWindow?.CurrentUser?.Id ?? 0;
*/
        var vm = new MyRequestsPageViewModel(touristId);

        // Delegat za navigaciju na CreateTourRequestPage
        vm.NavigateToCreateRequest = () =>
        {
            var createPage = new CreateTourRequestPage(touristId);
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
            var page = new ComplexTourRequestPage(complexRequest, touristId);
            this.NavigationService?.Navigate(page);
        };

        DataContext = vm;
    }
}