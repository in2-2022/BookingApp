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
    private readonly GuestNotificationService _notificationService = new GuestNotificationService();
    private readonly int _guestId;

    public int UnreadCount => _notificationService.GetUnreadCount(_guestId);

    public ICommand OpenNotificationsCommand { get; }

    public GuestOverviewViewModel(int guestId)
    {
        _guestId = guestId;

        OpenNotificationsCommand = new RelayCommand(_ => OpenNotifications());
    }

    private void OpenNotifications()
    {
        var page = new GuestNotificationsPage(_guestId);

        GuestOverview.MainFrameInstance.Navigate(page);
        OnPropertyChanged(nameof(UnreadCount)); // osvezi broj
    }
    
    public void RefreshUnreadCount()
    {
        OnPropertyChanged(nameof(UnreadCount));
    }
    
}