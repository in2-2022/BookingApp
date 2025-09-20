using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingFormViewModel : BaseViewModel, IDataErrorInfo
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;
        private readonly int _numberOfNights;

        private List<DateTime> _rawAvailableDates;
        
        public Action<Page> NavigateAction { get; set; }
        public string MaxGuestsInfo => $"Maximum allowed guests for this accommodation: {_accommodation.MaxGuestsNumber}";

        public BookingFormViewModel(Accommodation accommodation, User guest, ReservationService reservationService,
                                     int numberOfNights, DateTime from, DateTime to)
        {
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            _numberOfNights = numberOfNights;

            AvailableDates = new ObservableCollection<string>();
            FindAvailableDates(from, to);

            ConfirmReservationCommand = new RelayCommand(_ => ConfirmReservation(), _ => CanConfirm());
            
            IncreaseGuestsCommand = new RelayCommand(_ => 
            {
                if (CanIncreaseGuests) NumberOfGuests++;
            });

            DecreaseGuestsCommand = new RelayCommand(_ => 
            {
                if (NumberOfGuests > 1)
                    NumberOfGuests--;
            });
            BackCommand = new RelayCommand(_ => OnRequestNavigation?.Invoke(null));
        }

        public ObservableCollection<string> AvailableDates { get; }

        private string _selectedDate;
        public string SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(); }
        }
        
        private int _numberOfGuests = 1; // podrazumevano 1
        public int NumberOfGuests
        {
            get => _numberOfGuests;
            set
            {
                if (value != _numberOfGuests)
                {
                    _numberOfGuests = value;
                    OnPropertyChanged(); OnPropertyChanged(nameof(CanIncreaseGuests));
                }
            }
        }

        public ICommand ConfirmReservationCommand { get; }
        
        public ICommand IncreaseGuestsCommand { get; }
        public ICommand DecreaseGuestsCommand { get; }
        public ICommand BackCommand { get; }
        public event Action<Page> OnRequestNavigation;
        public string Error => null;
        public bool CanIncreaseGuests => NumberOfGuests < _accommodation.MaxGuestsNumber;
        
        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(NumberOfGuests) && NumberOfGuests==0)
                {
                    return "This field is required.";
                }
                return null;
            }
        }
        
        private bool IsStrictlyNumber(int number)
        {
            return number > 0 && number % 1 == 0;
        }

        private void FindAvailableDates(DateTime from, DateTime to)
        {
            _rawAvailableDates = _reservationService.FindAvailableStartDates(_accommodation.Id, from, to, _numberOfNights);

            if (!_rawAvailableDates.Any())
            {
                var altFrom = to.AddDays(1);
                var altTo = altFrom.AddMonths(4);
                _rawAvailableDates = _reservationService.FindAvailableStartDates(_accommodation.Id, altFrom, altTo, _numberOfNights);

                if (!_rawAvailableDates.Any())
                {
                    MessageBox.Show("No available dates found even outside selected range.");
                    return;
                }
                MessageBox.Show("No dates found in selected range. Showing alternatives.");
            }

            foreach (var d in _rawAvailableDates)
            {
                AvailableDates.Add($"{d:yyyy-MM-dd} → {d.AddDays(_numberOfNights):yyyy-MM-dd}");
            }
        }

        private bool CanConfirm()
        {
            return !string.IsNullOrEmpty(SelectedDate) && NumberOfGuests > 0 && NumberOfGuests <= _accommodation.MaxGuestsNumber && IsStrictlyNumber(NumberOfGuests);
        }

        private void ConfirmReservation()
        {
            if (!CanConfirm())
            {
                MessageBox.Show($"Enter valid guests number (≤ {_accommodation.MaxGuestsNumber}) and select a date.");
                return;
            }

            int index = AvailableDates.IndexOf(SelectedDate);
            var start = _rawAvailableDates[index];

            var reservation = BuildReservation();

            _reservationService.CreateReservation(reservation);

            var result = MessageBox.Show("You can see all your bookings on the \"MyBookings\" page.\n Click \"Okay\" to be redirected\nthere",
                "Reservation confirmed!",
                MessageBoxButton.OKCancel, MessageBoxImage.Information);

            if (result == MessageBoxResult.OK)
            {
                NavigateAction?.Invoke(new GuestBookingsPage(_guest));
            }
            
            
        }

        private Reservation BuildReservation()
        {
            int index = AvailableDates.IndexOf(SelectedDate);
            var start = _rawAvailableDates[index];

            return new Reservation
            {
                Id = _reservationService.GetNextId(),
                GuestId = _guest.Id,
                AccommodationId = _accommodation.Id,
                CheckInDate = start,
                NumberOfNights = _numberOfNights,
                NumberOfGuests = NumberOfGuests
            };
        }
    }
}
