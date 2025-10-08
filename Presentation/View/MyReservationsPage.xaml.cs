using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Presentation.View
{
    public partial class MyReservationsPage : Page
    {
        private readonly AccommodationService _accommodationService;
        private readonly ReservationService _reservationService;
        private readonly UserService _userService;
        private readonly GuestRatingService _guestRatingService;
        private readonly OwnerNotificationService _ownerNotificationService;

        public User LoggedInUser { get; set; }

        public MyReservationsPage(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            _accommodationService = new AccommodationService();
            _reservationService = new ReservationService();
            _userService = new UserService();
            _guestRatingService = new GuestRatingService();
            _ownerNotificationService = new OwnerNotificationService(); // dodaj servis
            LoadReservations();
        }

        private void LoadReservations()
        {
            var myAccommodations = _accommodationService.GetAll().Where(a => a.OwnerId == LoggedInUser.Id).ToList();
            var reservations = myAccommodations
                .SelectMany(acc => GetReservationsForAccommodation(acc))
                .OrderByDescending(r => r.CanRate) // neocenjene prve
                .ThenByDescending(r => r.CheckInDate)
                .ToList();

            ReservationsList.ItemsSource = reservations;
            //ShowUnratedReminder(reservations);
        }


        private IEnumerable<ReservationViewModel> GetReservationsForAccommodation(Accommodation accommodation)
        {
            var reservationsForAcc = _reservationService.GetAll()
                .Where(r => r.AccommodationId == accommodation.Id);

            foreach (var r in reservationsForAcc)
            {
                var guest = _userService.GetGuestNameById(r.GuestId);
                var rating = _guestRatingService.GetAll()
                    .FirstOrDefault(gr => gr.ReservationId == r.Id);
                
                bool hasNoRating = rating == null;
                bool alreadyCheckedOut = r.CheckOutDate <= DateTime.Now;
                bool withinRatingPeriod = (DateTime.Now - r.CheckOutDate).TotalDays <= 5;

                yield return new ReservationViewModel
                {
                    ReservationId = r.Id,
                    GuestId = r.GuestId,
                    GuestName = guest,
                    AccommodationName = accommodation.Name,
                    AccommodationImage = accommodation.ImagePaths.FirstOrDefault(),
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    CleanlinessRating = rating?.Cleanliness,
                    RuleRespectRating = rating?.Rules,
                    Comment = rating?.Comment ?? "",
                    GuestRatingId = r.GuestRatingId != 0 ? r.GuestRatingId : (int?)null,
                    CanRate = alreadyCheckedOut && hasNoRating && withinRatingPeriod
                };
            }
        }

        public List<OwnerNotification> GetUnratedGuestNotifications()
        {
            var myAccommodations = _accommodationService.GetAll()
                .Where(a => a.OwnerId == LoggedInUser.Id);

            var notifications = new List<OwnerNotification>();

            foreach (var acc in myAccommodations)
            {
                var reservations = GetReservationsForAccommodation(acc)
                    .Where(r => r.CanRate);

                foreach (var r in reservations)
                {
                    var notification = new OwnerNotification
                    {
                        Id = _ownerNotificationService.GetNextId(),
                        OwnerId = LoggedInUser.Id,
                        Text = $"You have {r.GuestName} to rate for {r.AccommodationName}",
                        RecievedAt = DateTime.Now,
                        IsRead = false
                    };

                    notifications.Add(notification);

                    // Sačuvaj notifikaciju u servisu/repo
                    _ownerNotificationService.CreateNotification(notification.OwnerId, notification.Text);
                }
            }

            return notifications;
        }

        private void ShowUnratedReminder(List<ReservationViewModel> reservations)
        {
            var unrated = reservations.Where(r => r.CanRate).ToList();
            if (!unrated.Any()) return;

            string message = $"You have {unrated.Count} guests that are not yet rated. You can submit the rating within 5 days after checkout.";
            MessageBox.Show(message, "Reminder", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RateGuest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.DataContext is not ReservationViewModel reservation) return;

            var rateWindow = new GuestRatingWindow(
                reservation.GuestId,
                LoggedInUser.Id,
                _reservationService.GetReservationById(reservation.ReservationId).AccommodationId,
                reservation.ReservationId
            );

            if (rateWindow.ShowDialog() == true)
            {
                var newRating = rateWindow.NewGuestRating;
                ApplyRatingToReservation(reservation, newRating);
            }
        }

        private void ApplyRatingToReservation(ReservationViewModel reservation, GuestRating newRating)
        {
            reservation.CleanlinessRating = newRating.Cleanliness;
            reservation.RuleRespectRating = newRating.Rules;
            reservation.Comment = newRating.Comment;
            reservation.GuestRatingId = newRating.Id;
            reservation.CanRate = false;

            ReservationsList.Items.Refresh();

            var res = _reservationService.GetReservationById(reservation.ReservationId);
            res.GuestRatingId = newRating.Id;
            _reservationService.UpdateReservation(res);
        }
    }

    public class ReservationViewModel
    {
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public string GuestName { get; set; }
        public string AccommodationName { get; set; }
        public string AccommodationImage { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int? CleanlinessRating { get; set; }
        public int? RuleRespectRating { get; set; }
        public string Comment { get; set; }
        public int? GuestRatingId { get; set; }
        public bool CanRate { get; set; }

        public List<string> CleanlinessStars => GenerateStars(CleanlinessRating);
        public List<string> RuleRespectStars => GenerateStars(RuleRespectRating);

        private List<string> GenerateStars(int? rating)
        {
            var stars = new List<string>();
            for (int i = 1; i <= 5; i++)
                stars.Add(i <= rating ? "Gold" : "LightGray");
            return stars;
        }
    }
}
