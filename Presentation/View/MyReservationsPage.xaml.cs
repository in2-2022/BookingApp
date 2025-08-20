using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Presentation.View
{
    public partial class MyReservationsPage : Page
    {
        private readonly AccommodationService _accommodationService;
        private readonly ReservationService _reservationService;
        private readonly UserService _userService;
        private readonly GuestRatingService _guestRatingService;

        public User LoggedInUser { get; set; }

        public MyReservationsPage(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            _accommodationService = new AccommodationService();
            _reservationService = new ReservationService();
            _userService = new UserService();
            _guestRatingService = new GuestRatingService();
            LoadReservations();
        }

        private void LoadReservations()
        {
            var myAccommodations = _accommodationService.GetAll().Where(a => a.OwnerId == LoggedInUser.Id).ToList();
            var reservations = new List<ReservationViewModel>();

            foreach (var acc in myAccommodations)
            {
                var resForAcc = _reservationService.GetAll().Where(r => r.AccommodationId == acc.Id).ToList();

                foreach (var r in resForAcc)
                {
                    var guest = _userService.GetGuestNameById(r.GuestId);

                    var rating = _guestRatingService.GetAll()
                        .FirstOrDefault(gr => gr.ReservationId == r.Id);


                    reservations.Add(new ReservationViewModel
                    {
                        ReservationId = r.Id,
                        GuestId = r.GuestId,
                        GuestName = guest,
                        AccommodationName = acc.Name,
                        AccommodationImage = acc.ImagePaths.FirstOrDefault(),
                        CheckInDate = r.CheckInDate,
                        CheckOutDate = r.CheckOutDate,
                        CleanlinessRating = rating?.Cleanliness,
                        RuleRespectRating = rating?.Rules,
                        Comment = rating?.Comment ?? "",
                        GuestRatingId = r.GuestRatingId != 0 ? r.GuestRatingId : (int?)null,
                        CanRate = r.CheckOutDate <= DateTime.Now 
                                  && rating == null 
                                  && (DateTime.Now - r.CheckOutDate).TotalDays <= 5

                    });
                }
            }

            ReservationsList.ItemsSource = reservations.OrderByDescending(r => r.CheckInDate);
            
            var unrated = reservations
                .Where(res => res.CanRate)
                .ToList();

            if (unrated.Any())
            {
                string message = "Podsetnik: imate " + unrated.Count + " gosta koje još niste ocenili. Rok je 5 dana nakon odjave.";
                MessageBox.Show(message, "Podsetnik za ocenjivanje", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void RateGuest_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var reservation = button.DataContext as ReservationViewModel;
            if (reservation == null) return;

            var rateWindow = new GuestRatingWindow(
                reservation.GuestId,
                LoggedInUser.Id,
                _reservationService.GetReservationById(reservation.ReservationId).AccommodationId,
                reservation.ReservationId
            );

            if (rateWindow.ShowDialog() == true)
            {
                var newRating = rateWindow.NewGuestRating;

                reservation.CleanlinessRating = newRating.Cleanliness;
                reservation.RuleRespectRating = newRating.Rules;
                reservation.Comment = newRating.Comment;
                reservation.GuestRatingId = newRating.Id;
                reservation.CanRate = false;

                ReservationsList.Items.Refresh();
                
                var res = _reservationService.GetReservationById(reservation.ReservationId);
                res.GuestRatingId = newRating.Id;   // poveži rezervaciju sa GuestRating-om
                _reservationService.UpdateReservation(res); 
            }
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

        public List<string> CleanlinessStars
        {
            get
            {
                var stars = new List<string>();
                for (int i = 1; i <= 5; i++)
                    stars.Add(i <= CleanlinessRating ? "Gold" : "LightGray");
                return stars;
            }
        }

        public List<string> RuleRespectStars
        {
            get
            {
                var stars = new List<string>();
                for (int i = 1; i <= 5; i++)
                    stars.Add(i <= RuleRespectRating ? "Gold" : "LightGray");
                return stars;
            }
        }
    }
}
