using System;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingPageViewModel : BaseViewModel
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;

        public BookingPageViewModel(Accommodation accommodation, User guest, ReservationService reservationService)
        {
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;

            FindDatesCommand = new RelayCommand(_ => FindDates());
            
            IncreaseNightsCommand = new RelayCommand(_ =>
            {
                NumberOfNights++;
            });

            DecreaseNightsCommand = new RelayCommand(_ =>
            {
                if (NumberOfNights > 1) // najmanje 1 
                    NumberOfNights--;
            });
        }
        
        private int _numberOfNights = 1;
        public int NumberOfNights
        {
            get => _numberOfNights;
            set { _numberOfNights = value; OnPropertyChanged(); }
        }

       /*private int _numberOfNights;
        public int NumberOfNights
        {
            get => _numberOfNights;
            set { _numberOfNights = value; OnPropertyChanged(); }
        }  */

        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set { _fromDate = value; OnPropertyChanged(); }
        }

        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set { _toDate = value; OnPropertyChanged(); }
        }

        public ICommand FindDatesCommand { get; }
        
        public ICommand IncreaseNightsCommand { get; }
        public ICommand DecreaseNightsCommand { get; }

        private void FindDates()
        {
            if (NumberOfNights < _accommodation.MinReservationDays)
            {
                MessageBox.Show($"Number of nights must be ≥ {_accommodation.MinReservationDays}");
                return;
            }

            if (FromDate == null || ToDate == null)
            {
                MessageBox.Show("Please select both start and end dates.");
                return;
            }

            if (ToDate < FromDate)
            {
                MessageBox.Show("End date must be after start date.");
                return;
            }

            // Otvaramo novi page sa rezultatima
            var bookingStep2Page = new BookingFormPage(_accommodation, _guest, _reservationService, NumberOfNights, FromDate.Value, ToDate.Value);
            GuestOverview.MainFrameInstance.Navigate(bookingStep2Page);
        }
    }
}
