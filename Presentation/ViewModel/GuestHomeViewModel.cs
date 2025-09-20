using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel;

public class GuestHomeViewModel: BaseViewModel, IDataErrorInfo
{
    private readonly User _guest;
    private readonly ReservationService _reservationService;
    private readonly AccommodationService _accommodationService;

    public Action<Page> NavigateAction { get; set; }
    public GuestHomeViewModel(User guest, ReservationService reservationService, AccommodationService accommodationService)
    {
        _guest = guest;
        _reservationService = reservationService;
        _accommodationService = accommodationService;

        NumberOfGuests = 1;
        NumberOfNights = 1;

        IncreaseGuestsCommand = new RelayCommand(_ => NumberOfGuests++);
        DecreaseGuestsCommand = new RelayCommand(_ => { if (NumberOfGuests > 1) NumberOfGuests--; });

        IncreaseDaysCommand = new RelayCommand(_ => NumberOfNights++);
        DecreaseDaysCommand = new RelayCommand(_ => { if (NumberOfNights > 1) NumberOfNights--; });

        FindAccommodationsCommand = new RelayCommand(_ => FindAccommodations());
    }

    private int _numberOfGuests;
    public int NumberOfGuests
    {
        get => _numberOfGuests;
        set
        {
            if (_numberOfGuests != value)
            {
                _numberOfGuests = value;
                OnPropertyChanged(nameof(NumberOfGuests));
            }
        }
    }

    private int _numberOfNights;
    public int NumberOfNights
    {
        get => _numberOfNights;
        set
        {
            if (_numberOfNights != value)
            {
                _numberOfNights = value;
                OnPropertyChanged(nameof(NumberOfNights));
                // promena broja dana moze uticati na validaciju date-rangea
                OnPropertyChanged(nameof(FromDate));
                OnPropertyChanged(nameof(ToDate));
            }
        }
    }
    
    private DateTime? _toDate;
    public DateTime? ToDate
    {
        get => _toDate;
        set
        {
            _toDate = value;
            OnPropertyChanged(nameof(ToDate));
            // promena startnog datuma moze uticati na validaciju date rangea
            OnPropertyChanged(nameof(FromDate));
        }
    }

    private DateTime? _fromDate;
    public DateTime? FromDate
    {
        get => _fromDate;
        set
        {
            _fromDate = value;
            OnPropertyChanged(nameof(FromDate));
            // promena startnog datuma moze uticati na validaciju date rangea
            OnPropertyChanged(nameof(ToDate));
        }
    }
    

    public ICommand IncreaseGuestsCommand { get; }
    public ICommand DecreaseGuestsCommand { get; }
    public ICommand IncreaseDaysCommand { get; }
    public ICommand DecreaseDaysCommand { get; }
    public ICommand FindAccommodationsCommand { get; }
    public string Error => null;
    
    public string this[string columnName]
    {
        get
        {
            if (columnName == nameof(NumberOfNights) || columnName == nameof(NumberOfGuests))
            {
                if (NumberOfGuests == 0 && NumberOfNights == 0)
                {
                    return "This field is required.";
                }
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
        if (NumberOfGuests <= 0 || NumberOfNights <= 0 || NumberOfGuests > 25 || NumberOfNights > 60 || !IsStrictlyNumber(NumberOfGuests) || !IsStrictlyNumber(NumberOfNights))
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

    private void FindAccommodations()
    {
        if (HasErrors())
        {
            System.Windows.MessageBox.Show("Please fix the validation errors before continuing(they are highlighted in red).", 
                "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var page = new WhereverWheneverPage(_guest, _reservationService, _accommodationService,
            NumberOfGuests, NumberOfNights, FromDate, ToDate);
        NavigateAction?.Invoke(page);
        if (page.DataContext is WhereverWheneverViewModel vm)
        {
            vm.OnRequestNavigation += p =>
            {
                // Back navigacija: vrati na WW
                GuestOverview.MainFrameInstance.GoBack();
            };
        }
    }
    
}
    