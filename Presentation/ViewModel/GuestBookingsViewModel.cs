using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.Commands;
using BookingApp.Presentation.View;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestBookingsViewModel : BaseViewModel
    {
        private readonly User _guest;
        private readonly OwnerRatingService _ownerRatingService;
        private readonly ReservationService _reservationService;
        private readonly AccommodationService _accommodationService;
        private readonly ReschedulingRequestService _reschedulingRequestService;

        public ObservableCollection<ReservationDto> Reservations { get; set; }

        public ICommand RateCommand { get; }
        public ICommand RescheduleCommand { get; }

        public GuestBookingsViewModel(User guest, OwnerRatingService ownerRatingService, ReservationService reservationService,
            AccommodationService accommodationService, ReschedulingRequestService reschedulingRequestService)
        {
            _guest = guest;
            _ownerRatingService = ownerRatingService;
            _reservationService = reservationService;
            _accommodationService = accommodationService;
            _reschedulingRequestService = reschedulingRequestService;

            Reservations = new ObservableCollection<ReservationDto>(_reservationService.GetReservationsForGuest(_guest.Id));

            RateCommand = new RelayCommand(Rate);
            RescheduleCommand = new RelayCommand(Reschedule);
        }

        private void Rate(object parameter)
        {
            if (parameter is int reservationId)
            {
                OnRequestNavigation?.Invoke(new OwnerRatingForm(reservationId, _guest, _ownerRatingService, _accommodationService, _reservationService));
            }
        }

        private void Reschedule(object parameter)
        {
            if (parameter is int reservationId)
            {
                OnRequestNavigation?.Invoke(new GuestReschedulingRequestForm(reservationId, _guest, _accommodationService,
                    _reservationService, _reschedulingRequestService));
            }
        }

        // Event ka View-u (code behind hendluje navigaciju)
        public event Action<Page> OnRequestNavigation;
    }
}
