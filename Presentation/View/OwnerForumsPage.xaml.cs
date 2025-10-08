using BookingApp.Domain.Model;
using BookingApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;

namespace BookingApp.Presentation.View
{
    public partial class OwnerForumsPage : Page
    {
        private readonly ForumService _forumService;
        private readonly User _loggedInUser;
        private readonly OwnerNotificationService _notificationService;
        private readonly AccommodationService _accommodationService;

        public ObservableCollection<Forum> OwnerForums { get; set; }
        public ObservableCollection<OwnerNotification> NewForumsNotifications { get; set; }

        public OwnerForumsPage(User loggedInUser)
        {
            InitializeComponent();

            _loggedInUser = loggedInUser;
            _forumService = new ForumService();
            _notificationService = new OwnerNotificationService();
            _accommodationService = new AccommodationService();

            // Učitaj forume gde vlasnik ima smeštaj
            var allForums = _forumService.GetAllForums();
            OwnerForums = new ObservableCollection<Forum>(
                allForums.Where(f => OwnerHasAccommodationOnForumLocation(f))
            );

            // Učitaj obaveštenja iz servisa i filtriraj na nepročitana
            var notifications = _notificationService.GetByOwnerId(_loggedInUser.Id)
                                                    .Where(n => !n.IsRead)
                                                    .ToList();
            NewForumsNotifications = new ObservableCollection<OwnerNotification>(notifications);

            DataContext = this;
        }

        // Provera da li vlasnik ima smeštaj na lokaciji foruma
        private bool OwnerHasAccommodationOnForumLocation(Forum forum)
        {
            var parts = forum.Location.Split(',', StringSplitOptions.TrimEntries);
            var city = parts[0];
            var country = parts[1];

            var accommodations = _accommodationService.GetByOwnerId(_loggedInUser.Id);
            return accommodations.Any(a =>
                a.City == city &&
                a.Country == country
            );
        }

        // Dugme "Open Forum"
        private void ViewForum_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Forum forum)
            {
                var forumPage = new OwnerForumDetailsPage(forum, _loggedInUser);
                NavigationService.Navigate(forumPage);

                // Obeleži notifikaciju kao pročitanu ako postoji za ovaj forum
                var notification = NewForumsNotifications.FirstOrDefault(n => n.Text.Contains(forum.Location));
                if (notification != null)
                {
                    notification.IsRead = true;
                    _notificationService.Update(notification);
                    NewForumsNotifications.Remove(notification);
                }
            }
        }
    }
}
