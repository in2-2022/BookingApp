using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Presentation.ViewModel;
using System.Collections.Generic;

namespace BookingApp.Presentation.View
{
    public partial class ReschedulingRequestsPageWithTabs : Page
    {
        // --- Za rescheduling requests ---
        private readonly ReservationService _reservationService;
        private readonly ReschedulingRequestService _reschedulingRequestService;
        public ObservableCollection<ManageRequestViewModel> Requests { get; set; }

        // --- Za guest feedback ---
        private readonly OwnerRatingService _ownerRatingService;
        private readonly UserService _userService;
        private readonly AccommodationService _accommodationService;
        public ObservableCollection<OwnerRatingDto> GuestFeedbacks { get; set; }

        // --- Za reservations ---
        private readonly GuestRatingService _guestRatingService;
        public ObservableCollection<ReservationViewModel> Reservations { get; set; }

        public User LoggedInUser { get; set; }

        public ReschedulingRequestsPageWithTabs(User user)
        {
            InitializeComponent();

            LoggedInUser = user;

            // --- Inicijalizacija servisa ---
            _reservationService = new ReservationService();
            _reschedulingRequestService = new ReschedulingRequestService();
            _ownerRatingService = new OwnerRatingService();
            _userService = new UserService();
            _accommodationService = new AccommodationService();
            _guestRatingService = new GuestRatingService();

            // --- Load Requests ---
            Requests = new ObservableCollection<ManageRequestViewModel>(
                _reschedulingRequestService.GetPendingRequestsForOwner(LoggedInUser.Id)
                    .Select(r => new ManageRequestViewModel(r, _reservationService))
            );

            // --- Load Guest Feedback ---
            var ratings = _ownerRatingService.GetGuestFeedbackForOwner(LoggedInUser.Id);
            GuestFeedbacks = new ObservableCollection<OwnerRatingDto>(
                ratings.Select(r => new OwnerRatingDto
                {
                    GuestName = _userService.GetGuestNameById(r.GuestId),
                    AccommodationName = _accommodationService.GetAccommodationNameById(r.AccommodationId),
                    Cleanliness = r.Cleanliness,
                    OwnerCorrectness = r.OwnerCorectness,
                    ImagePaths = r.ImagePaths,
                    Comment = r.Comment
                })
            );

            // --- Load Reservations ---
            LoadReservations();

            DataContext = this;
        }

        // ------------------- RESCHEDULING REQUESTS -------------------
        public void Approve(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                var request = _reschedulingRequestService.GetById(requestId);
                _reschedulingRequestService.AcceptRequest(request);

                var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                if (vm != null)
                    vm.Status = ReschedulingRequest.StatusType.Accepted; // update UI
            }
        }

        public void Reject(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                var popup = new RejectCommentWindow
                {
                    Owner = Window.GetWindow(this)
                };
                bool? result = popup.ShowDialog();

                if (result == true)
                {
                    var request = _reschedulingRequestService.GetById(requestId);

                    var vm = Requests.FirstOrDefault(r => r.ManageRequestId == request.Id);
                    if (vm != null)
                    {
                        vm.Comment = string.IsNullOrWhiteSpace(popup.Comment) ? null : popup.Comment;
                        vm.Status = ReschedulingRequest.StatusType.Declined;
                    }

                    _reschedulingRequestService.DeclineRequest(request, popup.LeaveComment ? popup.Comment : null);

                    DataContext = null;
                    DataContext = this;
                }
            }
        }

        // ------------------- GUEST FEEDBACK -------------------
        private void LoadFeedback()
        {
            var ratings = _ownerRatingService.GetGuestFeedbackForOwner(LoggedInUser.Id);

            var feedbackList = ratings.Select(r => new OwnerRatingDto
            {
                GuestName = _userService.GetGuestNameById(r.GuestId),
                AccommodationName = _accommodationService.GetAccommodationNameById(r.AccommodationId),
                Cleanliness = r.Cleanliness,
                OwnerCorrectness = r.OwnerCorectness,
                ImagePaths = r.ImagePaths,
                Comment = r.Comment
            }).ToList();

            // GuestFeedbackList.ItemsSource = feedbackList;
        }

        private void PostReview_Click(object sender, RoutedEventArgs e)
        {
            // Logika za dodavanje komentara/recenzije, ako je potrebno
        }

        // ------------------- RESERVATIONS -------------------
        private void LoadReservations()
        {
            var myAccommodations = _accommodationService.GetAll().Where(a => a.OwnerId == LoggedInUser.Id).ToList();
            var reservations = myAccommodations
                .SelectMany(acc => GetReservationsForAccommodation(acc))
                .OrderByDescending(r => r.CanRate)
                .ThenByDescending(r => r.CheckInDate)
                .ToList();

            Reservations = new ObservableCollection<ReservationViewModel>(reservations);
            DataContext = this;
            //ShowUnratedReminder(reservations);
        }

        private IEnumerable<ReservationViewModel> GetReservationsForAccommodation(Accommodation accommodation)
        {
            var reservationsForAcc = _reservationService.GetAll().Where(r => r.AccommodationId == accommodation.Id);

            foreach (var r in reservationsForAcc)
            {
                var guestName = _userService.GetGuestNameById(r.GuestId);
                var rating = _guestRatingService.GetAll().FirstOrDefault(gr => gr.ReservationId == r.Id);

                yield return new ReservationViewModel
                {
                    ReservationId = r.Id,
                    GuestId = r.GuestId,
                    GuestName = guestName,
                    AccommodationName = accommodation.Name,
                    AccommodationImage = accommodation.ImagePaths.FirstOrDefault(),
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    CleanlinessRating = rating?.Cleanliness,
                    RuleRespectRating = rating?.Rules,
                    Comment = rating?.Comment ?? "",
                    GuestRatingId = rating?.Id,
                    CanRate = r.CheckOutDate <= DateTime.Now && rating == null && (DateTime.Now - r.CheckOutDate).TotalDays <= 5
                };
            }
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

            var res = _reservationService.GetReservationById(reservation.ReservationId);
            res.GuestRatingId = newRating.Id;
            _reservationService.UpdateReservation(res);

            // Refresh ObservableCollection da XAML vidi promene
            var index = Reservations.IndexOf(reservation);
            if (index >= 0)
            {
                Reservations.RemoveAt(index);
                Reservations.Insert(index, reservation);
            }
        }
        private void FeedbackTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FeedbackTabs.SelectedItem is TabItem tab)
                PageTitle.Text = tab.Header.ToString();
        }


    }
/*
    // ViewModel ostaje isti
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

        // Ovo su zvezdice koje XAML može bindovati
        public ObservableCollection<string> CleanlinessStars => GenerateStars(CleanlinessRating);
        public ObservableCollection<string> RuleRespectStars => GenerateStars(RuleRespectRating);

        private ObservableCollection<string> GenerateStars(int? rating)
        {
            var stars = new ObservableCollection<string>();
            int value = rating ?? 0;
            for (int i = 1; i <= 5; i++)
                stars.Add(i <= value ? "Gold" : "LightGray");
            return stars;
        }
    }
*/
}
