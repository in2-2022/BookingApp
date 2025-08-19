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
        private User LoggedInUser;
        private OwnerRatingService _ownerRatingService;
        private ReservationService _reservationService;
        private AccommodationService _accommodationService;
        private GuestReschedulingRequestService _guestReschedulingRequestService;
        
        public GuestBookingPage(User guest, OwnerRatingService ownerRatingService,  ReservationService reservationService, AccommodationService accommodationService,
            GuestReschedulingRequestService guestReschedulingRequestService)
        {
            InitializeComponent();
            _ownerRatingService = ownerRatingService;
            LoggedInUser = guest;
            _reservationService = reservationService;
            _accommodationService = accommodationService;
            _guestReschedulingRequestService = guestReschedulingRequestService;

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

        private void RescheduleClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int reservationId)
            {
                var reschedulingPage = new GuestReschedulingRequestForm(reservationId, LoggedInUser, _accommodationService,
                    _reservationService, _guestReschedulingRequestService);
                NavigationService?.Navigate(reschedulingPage);
            }
            
        }
        
        
        
        
    }
}
