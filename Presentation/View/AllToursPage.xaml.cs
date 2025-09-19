using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;

namespace BookingApp.Presentation.View;
public partial class AllToursPage : Page
{
    private readonly AllToursPageViewModel _viewModel;

    public AllToursPage()
    {
        InitializeComponent();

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

        DataContext = _viewModel;
    }
}