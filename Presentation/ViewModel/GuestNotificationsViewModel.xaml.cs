using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel;

public class GuestNotificationsViewModel:BaseViewModel
{
    private readonly GuestNotificationService _notificationService;
    private readonly int _guestId;

    public ObservableCollection<GuestNotificationDto> Notifications { get; set; }

    public ICommand MarkAsReadCommand { get; }

    public GuestNotificationsViewModel(int guestId, GuestNotificationService notificationService)
    {
        _guestId = guestId;
        _notificationService = notificationService;

        Notifications = new ObservableCollection<GuestNotificationDto>(
            _notificationService.GetGuestNotifications(_guestId)
        );

        //MarkAsReadCommand = new RelayCommand<GuestNotification>(MarkAsRead);
        MarkAsReadCommand = new RelayCommand(param => MarkAsRead(param as GuestNotificationDto));

    }

    private void MarkAsRead(GuestNotificationDto notification)
    {
        if (notification == null) return;

        _notificationService.MarkAsRead(notification.Id);
        OnPropertyChanged(nameof(Notifications));
        
        GuestOverview.OverviewVMInstance.RefreshUnreadCount();  //smanji broj neprocitanih kada se klikne
        var requestsPage = new GuestRequestsPage(
            new User { Id = _guestId }, // ovde prosledi stvarnog usera
            new ReschedulingRequestService()
        );
        GuestOverview.MainFrameInstance.Navigate(requestsPage);

    }   
}