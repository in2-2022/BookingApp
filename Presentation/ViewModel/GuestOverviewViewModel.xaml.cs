using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Presentation.View;
using BookingApp.Services;


namespace BookingApp.Presentation.ViewModel;

public class GuestOverviewViewModel : BaseViewModel
{
    private readonly GuestNotificationService _notificationService;
    private readonly int _guestId;

    public int UnreadCount => _notificationService.GetUnreadCount(_guestId);

    public ICommand OpenNotificationsCommand { get; }

    public GuestOverviewViewModel(int guestId, GuestNotificationService notificationService)
    {
        _guestId = guestId;
        _notificationService = notificationService;

        OpenNotificationsCommand = new RelayCommand(_ => OpenNotifications());
    }

    private void OpenNotifications()
    {
        var page = new GuestNotificationsPage(_guestId, _notificationService);

        GuestOverview.MainFrameInstance.Navigate(page);
        OnPropertyChanged(nameof(UnreadCount)); // osvezi broj
    }
    
    public void RefreshUnreadCount()
    {
        OnPropertyChanged(nameof(UnreadCount));
    }
    
}