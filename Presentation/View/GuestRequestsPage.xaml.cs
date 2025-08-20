using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class GuestRequestsPage : Page
{
    private User LoggedInUser;
    private ReschedulingRequestService _reschedulingRequestService;

    public GuestRequestsPage(User guest, ReschedulingRequestService reschedulingRequestService)
    {
        InitializeComponent();
        LoggedInUser = guest;
        _reschedulingRequestService = reschedulingRequestService;
        LoadRequests();
    }

    private void LoadRequests()
    {
        var requests = _reschedulingRequestService.GetAllRequestsForGuestView(LoggedInUser.Id);
        RequestsGrid.ItemsSource = requests;
    }

    private void RefreshClick(object sender, RoutedEventArgs e)
    {
        LoadRequests();
    }
}