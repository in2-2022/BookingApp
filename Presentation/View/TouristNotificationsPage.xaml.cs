using System.Collections.Generic;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class TouristNotificationsPage : Page
    {
        private readonly TouristNotificationService _notificationService;
        private readonly int _touristId;

        public TouristNotificationsPage(int touristId)
        {
            InitializeComponent();
            _touristId = touristId;
            _notificationService = new TouristNotificationService();
            NotificationsList.ItemsSource = _notificationService.GetByTouristId(touristId);

            LoadNotifications();
        }

        private void LoadNotifications()
        {
            var notifications = _notificationService.GetByTouristId(_touristId);
            NotificationsList.ItemsSource = notifications;
        }
    }
}