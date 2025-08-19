using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class GuestRequestsPage : Page
{
    private User LoggedInUser;
    private GuestReschedulingRequestService _guestReschedulingRequestService;

    public GuestRequestsPage(User guest, GuestReschedulingRequestService guestReschedulingRequestService)
    {
        InitializeComponent();
        LoggedInUser = guest;
        _guestReschedulingRequestService = guestReschedulingRequestService;
        LoadRequests();
    }

    private void LoadRequests()
    {
        var requests = _guestReschedulingRequestService.GetAllRequestsForGuest(LoggedInUser.Id);
        RequestsGrid.ItemsSource = requests;
    }

    private void RefreshClick(object sender, RoutedEventArgs e)
    {
        LoadRequests();
    }
}