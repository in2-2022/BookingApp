using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.View;

public partial class GuestNotificationsPage : Page
{
    private readonly GuestNotificationService _guestNotificationService;

    public ObservableCollection<GuestNotificationDto> Notifications { get; set; }

    public User LoggedInUser { get; }

    public GuestNotificationsPage(int guestId, GuestNotificationService notificationService)
    {
        InitializeComponent();
        //LoggedInUser = user;
        _guestNotificationService = notificationService;
        

        DataContext = new GuestNotificationsViewModel(guestId, notificationService);
    }

}