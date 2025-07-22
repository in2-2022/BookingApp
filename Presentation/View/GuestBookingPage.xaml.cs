using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.View
{
    public partial class GuestBookingPage:Page
    {
        public User LoggedInUser { get; set; }
        private OwnerRatingService _ownerRatingService;
        private ReservationService _reservationService;
        private AccommodationService _accommodationService;
        
        public GuestBookingPage(User guest, OwnerRatingService ownerRatingService,  ReservationService reservationService, AccommodationService accommodationService)
        {
            InitializeComponent();
            _ownerRatingService = ownerRatingService;
            LoggedInUser = guest;
            _reservationService = reservationService;
            _accommodationService = accommodationService;

            LoadReservations();
        }

        public void LoadReservations()
        {
            List<ReservationDto> reservations = _reservationService.GetReservationsForGuest(LoggedInUser.Id);
            BookingList.ItemsSource = reservations;
        }
        
        private void RateClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int reservationId)
            {
                var ratingPage = new OwnerRatingForm(reservationId, LoggedInUser, _ownerRatingService, _accommodationService, _reservationService);
                NavigationService?.Navigate(ratingPage);
            }  
        }
        
        
        
        
    }
}
