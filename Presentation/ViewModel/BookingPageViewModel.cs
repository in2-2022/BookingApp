using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel
{
    public class BookingPageViewModel : BaseViewModel, IDataErrorInfo
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;

        public BookingPageViewModel(Accommodation accommodation, User guest, ReservationService reservationService)
        {
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            NumberOfNights = _accommodation.MinReservationDays;
            FindDatesCommand = new RelayCommand(_ => FindDates());
            IncreaseNightsCommand = new RelayCommand(_ => NumberOfNights++);
            DecreaseNightsCommand = new RelayCommand(_ =>
            {
                if (CanDecreaseNights) NumberOfNights--;
            });
            BackCommand = new RelayCommand(_ => OnRequestNavigation?.Invoke(null));
        }
        
        private int _numberOfNights = 1;
        public int NumberOfNights
        {
            get => _numberOfNights;
            set { _numberOfNights = value; OnPropertyChanged(nameof(NumberOfNights));
                // promena broja dana moze uticati na validaciju date-rangea
                OnPropertyChanged(nameof(FromDate));
                OnPropertyChanged(nameof(ToDate)); OnPropertyChanged(nameof(CanDecreaseNights));}
            
        }

        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                _fromDate = value; OnPropertyChanged(nameof(FromDate));
                // promena startnog datuma moze uticati na validaciju date rangea
                OnPropertyChanged(nameof(ToDate));
            }
        }

        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set { _toDate = value; OnPropertyChanged(nameof(ToDate));
                // promena startnog datuma moze uticati na validaciju date rangea
                OnPropertyChanged(nameof(FromDate)); }
        }

        public ICommand FindDatesCommand { get; }
        
        public ICommand IncreaseNightsCommand { get; }
        public ICommand DecreaseNightsCommand { get; }
        public ICommand BackCommand { get; }
        public event Action<Page> OnRequestNavigation;
        public bool CanDecreaseNights => NumberOfNights > _accommodation.MinReservationDays;

        public string MinDaysMessage => $"Minimum stay for this accommodation is {_accommodation.MinReservationDays} nights.";
        public string Error => null;
        
        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(NumberOfNights) && NumberOfNights==0)
                {
                        return "This field is required.";
                }
                if (columnName == nameof(NumberOfNights) && !IsStrictlyNumber(NumberOfNights))
                {
                    return "Please enter a number.";
                }
                if (columnName == "ToDate" && ToDate < FromDate)
                {
                    return "End date cannot be before start date.";
                }
                else if (columnName == "FromDate" || columnName == "ToDate")
                {
                    if (ToDate - FromDate < TimeSpan.FromDays(NumberOfNights))
                    {
                        return "Period must be at least as long as num of days.";
                    }
                }
                return null;
            }
        }
        
        //da li uopste moze da se pretrazi
        public bool HasErrors()
        {
            if (!IsStrictlyNumber(NumberOfNights)) return true;
            if (NumberOfNights <= 0 ||  NumberOfNights > 60 )
            {
                return true;
            }
            if (FromDate != DateTime.Today && ToDate != DateTime.Today)
            {
                if (FromDate < DateTime.Today)
                {
                    return true;
                }
                if (ToDate < DateTime.Today)
                {
                    return true;
                }
                if (ToDate < FromDate)
                {
                    return true;
                }
                if ((ToDate - FromDate) < TimeSpan.FromDays(NumberOfNights))
                {
                    return true;
                }
            }
            return false;
        }
        private bool IsStrictlyNumber(int number)
        {
            return number > 0 && number % 1 == 0;
        }

        private void FindDates()
        {
            if (HasErrors())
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
            var bookingStep2Page = new BookingFormPage(_accommodation, _guest, _reservationService, NumberOfNights, FromDate.Value, ToDate.Value);
            GuestOverview.MainFrameInstance.Navigate(bookingStep2Page);
            if (bookingStep2Page.DataContext is BookingFormViewModel vm)
            {
                vm.OnRequestNavigation += p =>
                {
                    // Back navigacija: vrati na WW
                    GuestOverview.MainFrameInstance.GoBack();
                };
            }
        }
    }
}
