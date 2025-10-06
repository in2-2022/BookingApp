using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Commands;
using BookingApp.Presentation.View;
using System.Linq;
using System.Windows;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestBookingsViewModel : BaseViewModel
    {
        private readonly User _guest;
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly OwnerRatingService _ownerRatingService = new OwnerRatingService();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReschedulingRequestService _reschedulingRequestService = new ReschedulingRequestService();

        private ObservableCollection<ReservationDto> _allReservations;

        public ObservableCollection<ReservationDto> Reservations { get; set; }

        // Filter properties
        private bool _isFilterUpcoming;

        public bool IsFilterUpcoming
        {
            get => _isFilterUpcoming;
            set
            {
                if (_isFilterUpcoming != value)
                {
                    _isFilterUpcoming = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isFilterPast;

        public bool IsFilterPast
        {
            get => _isFilterPast;
            set
            {
                if (_isFilterPast != value)
                {
                    _isFilterPast = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isFilterAll;

        public bool IsFilterAll
        {
            get => _isFilterAll;
            set
            {
                if (_isFilterAll != value)
                {
                    _isFilterAll = value;
                    OnPropertyChanged();
                }
            }
        }
        
        private bool _isFilterCanceled;

        public bool IsFilterCanceled
        {
            get => _isFilterCanceled;
            set
            {
                if (_isFilterCanceled != value)
                {
                    _isFilterCanceled = value;
                    OnPropertyChanged();
                }
            }
        }
        
        private bool _isFilterActive;

        public bool IsFilterActive
        {
            get => _isFilterActive;
            set
            {
                if (_isFilterActive != value)
                {
                    _isFilterActive = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand RateCommand { get; }
        public ICommand RescheduleCommand { get; }
        public ICommand CancelCommand { get; }

        public ICommand FilterUpcomingCommand { get; }
        public ICommand FilterPastCommand { get; }
        public ICommand FilterAllCommand { get; }
        public ICommand FilterCanceledCommand { get; }
        public ICommand FilterActiveCommand { get; }

        public GuestBookingsViewModel(User guest)
        {
            _guest = guest;

            _allReservations =
                new ObservableCollection<ReservationDto>(_reservationService.GetReservationsForGuest(_guest.Id));
            Reservations = new ObservableCollection<ReservationDto>(_allReservations);

            RateCommand = new RelayCommand(Rate);
            RescheduleCommand = new RelayCommand(Reschedule);
            CancelCommand = new RelayCommand(Cancel);

            FilterUpcomingCommand = new RelayCommand(_ => FilterUpcoming());
            FilterPastCommand = new RelayCommand(_ => FilterPast());
            FilterAllCommand = new RelayCommand(_ => FilterAll());
            FilterActiveCommand = new RelayCommand(_ => FilterActive());
            FilterCanceledCommand = new RelayCommand(_ => FilterCanceled());

            // Default tab
            FilterAll();
        }

        private void FilterUpcoming()
        {
            var today = DateTime.Today;
            Reservations = new ObservableCollection<ReservationDto>(
                _allReservations.Where(r => r.CheckInDate > today && !r.IsCanceled).OrderBy(r => r.CheckInDate));
            OnPropertyChanged(nameof(Reservations));

            IsFilterUpcoming = true;
            IsFilterPast = false;
            IsFilterAll = false;
            IsFilterCanceled = false;
        }
        
        private void FilterActive()
        {
            var today = DateTime.Today;
            Reservations = new ObservableCollection<ReservationDto>(
                _allReservations.Where(r => r.CheckOutDate > today && today>= r.CheckInDate && !r.IsCanceled).OrderBy(r => r.CheckInDate));
            OnPropertyChanged(nameof(Reservations));

            IsFilterUpcoming = false;
            IsFilterPast = false;
            IsFilterAll = false;
            IsFilterCanceled = false;
            IsFilterActive = true;
        }

        private void FilterPast()
        {
            var today = DateTime.Today;
            Reservations = new ObservableCollection<ReservationDto>(
                _allReservations.Where(r => today >= r.CheckOutDate && !r.IsCanceled).OrderByDescending(r => r.CheckOutDate));
            OnPropertyChanged(nameof(Reservations));

            IsFilterUpcoming = false;
            IsFilterPast = true;
            IsFilterAll = false;
            IsFilterCanceled = false;
            IsFilterActive = false;
        }

        private void FilterAll()
        {
            Reservations = new ObservableCollection<ReservationDto>(_allReservations.OrderByDescending(r => r.CheckInDate));
            OnPropertyChanged(nameof(Reservations));

            IsFilterUpcoming = false;
            IsFilterPast = false;
            IsFilterAll = true;
            IsFilterCanceled = false;
            IsFilterActive = false;
        }
        
        private void FilterCanceled()
        {
            var today = DateTime.Today;
            Reservations = new ObservableCollection<ReservationDto>(
                _allReservations.Where(r => r.IsCanceled));
            OnPropertyChanged(nameof(Reservations));

            IsFilterCanceled = true;
            IsFilterUpcoming = false;
            IsFilterPast = false;
            IsFilterAll = false;
            IsFilterActive = false;
        }

        private void Cancel(object parameter)
        {
            if (parameter is int reservationId)
            {
               /* var reservation = _reservationService.GetReservationById(reservationId);
                var accommodationName = _accommodationService.GetAccommodationNameById(reservation.AccommodationId);
                var result = MessageBox.Show(
                    $"Are you sure you want to cancel reservation for {accommodationName} \n{reservation.CheckInDate.ToShortDateString()} - {reservation.CheckOutDate.ToShortDateString()}?",
                    "Confirm cancellation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question); */

               /* if (result == MessageBoxResult.Yes)
                { */
                    _reservationService.CancelReservation(reservationId);
                    System.Windows.MessageBox.Show("Reservation successfully canceled.", "Reservation Canceled",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    _allReservations =
                        new ObservableCollection<ReservationDto>(
                            _reservationService.GetReservationsForGuest(_guest.Id));
                    FilterUpcoming();

               // }
            }
        }

        private void Rate(object parameter)
        {
            if (parameter is int reservationId)
                OnRequestNavigation?.Invoke(new OwnerRatingForm(reservationId, _guest, _ownerRatingService,
                    _accommodationService, _reservationService));
        }

        private void Reschedule(object parameter)
        {
            if (parameter is int reservationId)
                OnRequestNavigation?.Invoke(new GuestReschedulingRequestForm(reservationId, _guest));
        }

        public event Action<Page> OnRequestNavigation;
    }
}

