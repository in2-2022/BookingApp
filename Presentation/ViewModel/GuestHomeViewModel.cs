using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class GuestHomeViewModel:ViewModelBase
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

        Guests = "1";
        Nights = "1";
        IncreaseGuestsCommand = new RelayCommand(_ =>
        {
            if (!int.TryParse(Guests, out int guests))
                guests = 1; 

            if (guests < 25) // maksimalno
                guests++;
            Guests = guests.ToString();
        });

        DecreaseGuestsCommand = new RelayCommand(_ =>
        {
            if (!int.TryParse(Guests, out int guests))
                guests = 1;
            if (guests > 1) // minimalno
                guests--;
            Guests = guests.ToString();
        });

        IncreaseDaysCommand = new RelayCommand(_ =>
        {
            if (!int.TryParse(Nights, out int nights))
                nights = 1; 

            if (nights < 60) // maksimalno
                nights++;
            Nights = nights.ToString();
        });
        DecreaseDaysCommand = new RelayCommand(_ =>
        {
            if (!int.TryParse(Nights, out int nights))
                nights = 1;
            if (nights > 1) // minimalno
                nights--;
            Nights = nights.ToString();
        });

        FindAccommodationsCommand = new RelayCommand(_ => FindAccommodations());
    }

    private string _guests;
    public string Guests
    {
        get => _guests;
        set
        {
            if (SetProperty(ref _guests, value))
            {
                ValidateGuests();
            }
        }
    }

    private string _nights;
    public string Nights
    {
        get => _nights;
        set
        {
            if (SetProperty(ref _nights, value))
            {
                ValidateNights();
                ValidateDateRange();
            }
        }
    }
    
    private DateTime? _toDate;
    public DateTime? ToDate
    {
        get => _toDate;
        set
        {
            if (SetProperty(ref _toDate, value))
            {
                ValidateDateRange();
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
    
    public ICommand IncreaseGuestsCommand { get; }
    public ICommand DecreaseGuestsCommand { get; }
    public ICommand IncreaseDaysCommand { get; }
    public ICommand DecreaseDaysCommand { get; }
    public ICommand FindAccommodationsCommand { get; }
    
    private void ValidateGuests()
    {
        ClearErrors(nameof(Guests));
        if (!int.TryParse(Guests, out int guests))
        {
            AddError(nameof(Guests), "Must be a number.");
            return;
        }
        if (guests < 1 || guests > 25)
            AddError(nameof(Guests), "Number of guests must be between 1 and 25.");
    }

    private void ValidateNights()
    {
        ClearErrors(nameof(Nights));
        if (!int.TryParse(Nights, out int nights))
        {
            AddError(nameof(Nights), "Must be a number.");
            return;
        }
        if (nights < 1 || nights > 60)
            AddError(nameof(Guests), "Number of guests must be between 1 and 60.");
    }

    private void ValidateDateRange()
    {
        ClearErrors(nameof(FromDate));
        ClearErrors(nameof(ToDate));

        if (FromDate.HasValue)
        {
            if (FromDate < DateTime.Today)
                AddError(nameof(FromDate), "Start date cannot be in the past.");
        }

        if (ToDate.HasValue)
        {
            if (ToDate < DateTime.Today)
                AddError(nameof(ToDate), "End date cannot be in the past.");
        }

        // Ovu proveru radimo samo ako su oba datuma postavljena
        if (FromDate.HasValue && ToDate.HasValue)
        {
            if (ToDate < FromDate)
                AddError(nameof(ToDate), "End date cannot be before start date.");

            if (int.TryParse(Nights, out int nights))
            {
                if ((ToDate - FromDate).Value.TotalDays < nights)
                    AddError(nameof(ToDate), $"Period must be at least {nights} days.");
            }
        }
    }

    private void FindAccommodations()
    {
        if (HasErrors)
        {
            System.Windows.MessageBox.Show("Please fix the validation errors before continuing(they are highlighted in red).", 
                "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var page = new WhereverWheneverPage(_guest, _reservationService, _accommodationService,
            int.Parse(Guests), int.Parse(Nights), FromDate, ToDate);
        NavigateAction?.Invoke(page);
    }
    
}
    