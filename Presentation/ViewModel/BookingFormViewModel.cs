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
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingFormViewModel : ViewModelBase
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

            ConfirmReservationCommand = new RelayCommand(_ => ConfirmReservation(), _ => CanConfirm);
            NumberOfGuests = "1";

           IncreaseGuestsCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(NumberOfGuests, out int guests))
                   guests = 1; 
               if (CanIncreaseGuests) 
                   guests++;
               NumberOfGuests = guests.ToString();
           });
           DecreaseGuestsCommand = new RelayCommand(_ =>
           {
               if (!int.TryParse(NumberOfGuests, out int guests))
                   guests = 1;
               if (guests>1) 
                   guests--;
               NumberOfGuests = guests.ToString();
           });
        }

        public ObservableCollection<string> AvailableDates { get; }

        private string _selectedDate;
        public string SelectedDate
        {
            get => _selectedDate;
            set { if (SetProperty(ref _selectedDate, value))
            {
                OnPropertyChanged(nameof(CanConfirm));
            } }
        }

        private string _numberOfGuests; 
        public string NumberOfGuests
        {
            get => _numberOfGuests;
            set
            {
                if (SetProperty(ref _numberOfGuests, value))
                {
                    ValidateGuests();
                    OnPropertyChanged(nameof(CanIncreaseGuests));
                    OnPropertyChanged(nameof(CanConfirm));
                }
            }
        }
        private void ValidateGuests()
        {
            ClearErrors(nameof(NumberOfGuests));

            if (!int.TryParse(NumberOfGuests, out int guests))
            {
                AddError(nameof(NumberOfGuests), "Please enter a number.");
            }
            else if (guests < 1)
            {
                AddError(nameof(NumberOfGuests), "Number of guests cannot be less than 1.");
            }
            else if (guests > _accommodation.MaxGuestsNumber)
            {
                AddError(nameof(NumberOfGuests), $"Number of guests cannot be greater than {_accommodation.MaxGuestsNumber}.");
            }

        }

        public ICommand ConfirmReservationCommand { get; }
        
        public ICommand IncreaseGuestsCommand { get; }
        public ICommand DecreaseGuestsCommand { get; }
        
        public bool CanIncreaseGuests => (int.Parse(NumberOfGuests) < _accommodation.MaxGuestsNumber);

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

        public bool CanConfirm=> SelectedDate != null && !HasErrors;
         

        private void ConfirmReservation()
        {

           if (!CanConfirm)
           {
               System.Windows.MessageBox.Show("Please fix the validation errors before continuing (they are highlighted in red).", 
                   "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
               return;
           }

            int index = AvailableDates.IndexOf(SelectedDate);
            var start = _rawAvailableDates[index];

            var reservation = BuildReservation();

            var question =MessageBox.Show("Are you sure You want to confirm this reservation?",
                "Reservation confirmation",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (question == MessageBoxResult.Yes)
            {
                _reservationService.CreateReservation(reservation);
                var result = MessageBox.Show("You can see all your bookings on the \"My Reservations\" page.\n Click \"Okay\" to be redirected\nthere",
                    "Reservation confirmed!",
                    MessageBoxButton.OKCancel, MessageBoxImage.Information);

                if (result == MessageBoxResult.OK)
                {
                    NavigateAction?.Invoke(new GuestBookingsPage(_guest));
                }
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
                NumberOfGuests = int.Parse(NumberOfGuests)
            };
        }
    }
}
