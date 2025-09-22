using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class BookingPage : Page
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private List<DateTime> _availableDates;
        public BookingPageViewModel VM => DataContext as BookingPageViewModel;

        public BookingPage(int accommodationId, User guest, ReservationService reservationService)
        {
            InitializeComponent();
            _accommodation = _accommodationService.GetById(accommodationId);
            _guest = guest;
            _reservationService = reservationService;

            DataContext = new BookingPageViewModel(_accommodation, guest, reservationService);
            VM._daysTextBox = DaysTextBox;
            VM._fromDatePickerControl = FromDatePicker;
            VM._toDatePickerControl = ToDatePicker;

        }

        public void StartDemoFromOverview()
        {
            VM.StartDemo();
        }

        public void StopDemoFromOverview()
        {
            VM.StopDemo();
        }

    }   
}
