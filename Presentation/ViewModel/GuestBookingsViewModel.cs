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
        private readonly OwnerRatingService _ownerRatingService = new OwnerRatingService();
        private readonly ReservationService _reservationService =  new ReservationService();
        private readonly AccommodationService _accommodationService =  new AccommodationService();
        private readonly ReschedulingRequestService _reschedulingRequestService =  new ReschedulingRequestService();

        public ObservableCollection<ReservationDto> Reservations { get; set; }

        public ICommand RateCommand { get; }
        public ICommand RescheduleCommand { get; }
        public ICommand CancelCommand { get; }

        public GuestBookingsViewModel(User guest)
        {
            _guest = guest;

            Reservations = new ObservableCollection<ReservationDto>(_reservationService.GetReservationsForGuest(_guest.Id));

            RateCommand = new RelayCommand(Rate);
            RescheduleCommand = new RelayCommand(Reschedule);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Cancel(object parameter)
        {
            if (parameter is int reservationId)
            {
                _reservationService.CancelReservation(reservationId);
                

                System.Windows.MessageBox.Show(
                    $"This reservation has been successfully canceled.");

                // Osveži listu rezervacija za gosta
                Reservations =
                    new ObservableCollection<ReservationDto>(_reservationService.GetReservationsForGuest(_guest.Id));
                OnPropertyChanged(nameof(Reservations));
            }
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
                OnRequestNavigation?.Invoke(new GuestReschedulingRequestForm(reservationId, _guest));
            }
        }

        // Event ka View-u (code behind hendluje navigaciju)
        public event Action<Page> OnRequestNavigation;
    }
}
