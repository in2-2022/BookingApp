using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.View;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingPageViewModel : ViewModelBase
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;

        public BookingPageViewModel(Accommodation accommodation, User guest, ReservationService reservationService)
        {
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            NumberOfNights = _accommodation.MinReservationDays.ToString();
            FindDatesCommand = new RelayCommand(_ => FindDates());
            IncreaseNightsCommand = new RelayCommand(_ =>
            {
                if (!int.TryParse(NumberOfNights, out int nights))
                    nights = 1; 
                if (nights < 60) // maksimalno
                    nights++;
                NumberOfNights = nights.ToString();
            });
            DecreaseNightsCommand = new RelayCommand(_ =>
            {
                if (!int.TryParse(NumberOfNights, out int nights))
                    nights = 1;
                if (CanDecreaseNights) 
                    nights--;
                NumberOfNights = nights.ToString();
            });
        }
        
        private string _numberOfNights;
        public string NumberOfNights
        {
            get => _numberOfNights;
            set { 
                if (SetProperty(ref _numberOfNights, value))
                {
                     ValidateNights();
                    ValidateDateRange();
                    OnPropertyChanged(nameof(CanDecreaseNights));
                }
            }
        }

        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (SetProperty(ref _fromDate, value))
                {
                    ValidateDateRange();
                }
            }
        }

        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set { if (SetProperty(ref _toDate, value))
            {
                ValidateDateRange();
            } }
        }

        public ICommand FindDatesCommand { get; }
        
        public ICommand IncreaseNightsCommand { get; }
        public ICommand DecreaseNightsCommand { get; }
        public bool CanDecreaseNights => (int.Parse(NumberOfNights) > _accommodation.MinReservationDays);

        public string MinDaysMessage => $"Minimum stay for this accommodation is {_accommodation.MinReservationDays} nights.";
        private bool IsStrictlyNumber(int number)
        {
            return number > 0 && number % 1 == 0;
        }
        private void ValidateNights()
        {
            ClearErrors(nameof(NumberOfNights));

            if (!int.TryParse(NumberOfNights, out int nights))
            {
                AddError(nameof(NumberOfNights), "Please enter a number.");
                return;
            }

            if (nights < _accommodation.MinReservationDays || nights > 60)
                AddError(nameof(NumberOfNights), $"Number of nights must be between {_accommodation.MinReservationDays} and 60.");
        }

        private void ValidateDateRange()
        {
            ClearErrors(nameof(FromDate));
            ClearErrors(nameof(ToDate));

            // Validacija FromDate
            if (FromDate.HasValue && FromDate < DateTime.Today)
                AddError(nameof(FromDate), "Start date cannot be in the past.");

            // Validacija ToDate
            if (ToDate.HasValue && ToDate < DateTime.Today)
                AddError(nameof(ToDate), "End date cannot be in the past.");

            if (FromDate.HasValue && ToDate.HasValue)
            {
                if (ToDate < FromDate)
                    AddError(nameof(ToDate), "End date cannot be before start date.");

                if (int.TryParse(NumberOfNights, out int nights))
                {
                    if ((ToDate - FromDate).Value.TotalDays < nights)
                        AddError(nameof(ToDate), $"Period must be at least {nights} days.");
                }
            }
        }

        private void FindDates()
        {
            if (HasErrors)
            {
                System.Windows.MessageBox.Show("Please fix the validation errors before continuing (they are highlighted in red).", 
                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FromDate == null || ToDate == null)
            {
                MessageBox.Show("Please select both start and end dates.");
                return;
            }

            // Otvaramo novi page sa rezultatima
            var bookingStep2Page = new BookingFormPage(_accommodation, _guest, _reservationService, int.Parse(NumberOfNights), FromDate.Value, ToDate.Value);
            GuestOverview.MainFrameInstance.Navigate(bookingStep2Page);
        }
    }
}
