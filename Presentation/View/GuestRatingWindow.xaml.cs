using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.Presentation.View
{
    public partial class GuestRatingWindow : Window
    {
        private int cleanlinessRating = 0;
        private int ruleRating = 0;

        private List<Button> cleanlinessStars = new();
        private List<Button> ruleStars = new();

        private int _guestId;
        private int _ownerId;
        private int _accommodationId;
        private int _reservationId;
        private GuestRatingService _guestRatingService;
        private ReservationService _reservationService;

        public GuestRating NewGuestRating { get; private set; }

        public GuestRatingWindow(int guestId, int ownerId, int accommodationId, int reservationId)
        {
            InitializeComponent();

            _guestId = guestId;
            _ownerId = ownerId;
            _accommodationId = accommodationId;
            _reservationId = reservationId;

            _guestRatingService = new GuestRatingService();
            _reservationService = new ReservationService();

            GenerateStars(CleanlinessStars, cleanlinessStars, Cleanliness_Hover, Cleanliness_Leave, Cleanliness_Click);
            GenerateStars(RuleStars, ruleStars, Rule_Hover, Rule_Leave, Rule_Click);
        }

        private void GenerateStars(StackPanel panel, List<Button> list, MouseEventHandler hover, MouseEventHandler leave, RoutedEventHandler click)
        {
            for (int i = 1; i <= 5; i++)
            {
                var star = new Button
                {
                    Content = "★",
                    FontSize = 24,
                    Tag = i,
                    Foreground = Brushes.Gray,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Cursor = Cursors.Hand
                };

                star.MouseEnter += hover;
                star.MouseLeave += leave;
                star.Click += click;

                list.Add(star);
                panel.Children.Add(star);
            }
        }

        private void HighlightStars(List<Button> stars, int value)
        {
            for (int i = 0; i < stars.Count; i++)
            {
                stars[i].Foreground = i < value ? Brushes.Gold : Brushes.Gray;
            }
        }

        private void Cleanliness_Hover(object sender, MouseEventArgs e) => HighlightStars(cleanlinessStars, int.Parse((sender as Button).Tag.ToString()));
        private void Cleanliness_Leave(object sender, MouseEventArgs e) => HighlightStars(cleanlinessStars, cleanlinessRating);
        private void Cleanliness_Click(object sender, RoutedEventArgs e)
        {
            cleanlinessRating = int.Parse((sender as Button).Tag.ToString());
            HighlightStars(cleanlinessStars, cleanlinessRating);
        }

        private void Rule_Hover(object sender, MouseEventArgs e) => HighlightStars(ruleStars, int.Parse((sender as Button).Tag.ToString()));
        private void Rule_Leave(object sender, MouseEventArgs e) => HighlightStars(ruleStars, ruleRating);
        private void Rule_Click(object sender, RoutedEventArgs e)
        {
            ruleRating = int.Parse((sender as Button).Tag.ToString());
            HighlightStars(ruleStars, ruleRating);
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (cleanlinessRating == 0 || ruleRating == 0)
            {
                MessageBox.Show("Please select a rating for all categories.");
                return;
            }

            var rating = new GuestRating
            {
                Id = _guestRatingService.GetNextId(),
                GuestId = _guestId,
                OwnerId = _ownerId,
                Cleanliness = cleanlinessRating,
                Rules = ruleRating,
                Comment = CommentBox.Text,
                CreationTime = DateTime.Now,
                AccommodationId = _accommodationId,
                ReservationId = _reservationId,
            };

            _guestRatingService.AddNewGuestRating(rating);

            var reservation = _reservationService.GetReservationById(_reservationId);
            reservation.GuestRatingId = rating.Id;
            _reservationService.UpdateReservation(reservation);

            NewGuestRating = rating;

            DialogResult = true;
            Close();
        }
    }
}
