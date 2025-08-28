using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class GuestRequestsPage : Page
{
    private User LoggedInUser;

    public GuestRequestsPage(User guest)
    {
        InitializeComponent();
        LoggedInUser = guest;
        DataContext = new GuestRequestsPageViewModel(guest);
        //LoadRequests();
    }

 /*   private void LoadRequests()
    {
        var requests = _reschedulingRequestService.GetAllRequestsForGuestView(LoggedInUser.Id);
        RequestsGrid.ItemsSource = requests;
    }

    private void RefreshClick(object sender, RoutedEventArgs e)
    {
        LoadRequests();
    }  */
}