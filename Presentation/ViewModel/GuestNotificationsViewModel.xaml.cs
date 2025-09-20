using System.Collections.ObjectModel;
using System.Linq;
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
    private readonly GuestNotificationService _notificationService = new GuestNotificationService();
    private readonly int _guestId;

    public ObservableCollection<GuestNotificationDto> Notifications { get; set; }

    public ICommand MarkAsReadCommand { get; }

    public GuestNotificationsViewModel(int guestId)
    {
        _guestId = guestId;

        Notifications = new ObservableCollection<GuestNotificationDto>(
            _notificationService.GetGuestNotifications(_guestId).OrderByDescending(x => x.ReceivedAt)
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
            new User { Id = _guestId } // ovde prosledi stvarnog usera
        );
        GuestOverview.MainFrameInstance.Navigate(requestsPage);

    }   
}