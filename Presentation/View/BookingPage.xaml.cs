using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class BookingPage : Page
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;
        private List<DateTime> _availableDates;

        public BookingPage(Accommodation accommodation, User guest,  ReservationService reservationService)
        {
            InitializeComponent();
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            
            DataContext = new BookingPageViewModel(accommodation, guest, reservationService);
            
        }

    }   
}
