using System;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel;

public class GuestHomeViewModel: BaseViewModel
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
                OnPropertyChanged();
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
                OnPropertyChanged();
            }
        }
    }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public ICommand IncreaseGuestsCommand { get; }
    public ICommand DecreaseGuestsCommand { get; }
    public ICommand IncreaseDaysCommand { get; }
    public ICommand DecreaseDaysCommand { get; }
    public ICommand FindAccommodationsCommand { get; }

    private void FindAccommodations()
    {
        var page = new WhereverWheneverPage(_guest, _reservationService, _accommodationService,
            NumberOfGuests, NumberOfNights, FromDate, ToDate);
        NavigateAction?.Invoke(page);
    }
}
    