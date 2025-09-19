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
    public MyRequestsPage()
    {
        InitializeComponent();
        
        /*var mainWindow = Application.Current.MainWindow as MainWindow;
        touristId = mainWindow?.CurrentUser?.Id ?? 0;
*/
        var vm = new MyRequestsPageViewModel();

        // Delegat za navigaciju na CreateTourRequestPage
        vm.NavigateToCreateRequest = () =>
        {
            var createPage = new CreateTourRequestPage();
            this.NavigationService?.Navigate(createPage);
        };

        // Delegat za back (ako želiš da imaš dugme za povratak)
        vm.GoBackAction = () =>
        {
            if (this.NavigationService?.CanGoBack == true)
                this.NavigationService.GoBack();
        };

        DataContext = vm;
    }
}