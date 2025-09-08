using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.View
{
    public partial class GuestBookingsPage:Page
    {
        private User LoggedInUser;
        private OwnerRatingService _ownerRatingService;
        private ReservationService _reservationService;
        private AccommodationService _accommodationService;
        private ReschedulingRequestService _reschedulingRequestService;
        
        private readonly GuestBookingsViewModel guestBookingsViewModel;
        
        public GuestBookingsPage(User guest)
        {
            InitializeComponent();
            LoggedInUser = guest;
           
           guestBookingsViewModel = new GuestBookingsViewModel(guest);
           guestBookingsViewModel.OnRequestNavigation += NavigateToPage;
           DataContext = guestBookingsViewModel;
        }
        
        private void NavigateToPage(Page page)
        {
            NavigationService?.Navigate(page);
        }

        
        
        
        
    }
}
