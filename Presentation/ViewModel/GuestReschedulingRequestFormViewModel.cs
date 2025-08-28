using System;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Windows;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Domain.Model;
using BookingApp.Commands;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestReschedulingRequestFormViewModel : BaseViewModel
    {
        private readonly User _guest;
        private readonly int _reservationId;
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly ReschedulingRequestService _reschedulingRequestService  = new ReschedulingRequestService();

        public string AccommodationName { get; set; }
        public DateTime OldStart { get; set; }
        public DateTime OldEnd { get; set; }

        private DateTime? _newStart;
        public DateTime? NewStart
        {
            get => _newStart;
            set { _newStart = value; OnPropertyChanged(); }
        }

        private DateTime? _newEnd;
        public DateTime? NewEnd
        {
            get => _newEnd;
            set { _newEnd = value; OnPropertyChanged(); }
        }

        public ICommand SendRequestCommand { get; }

        public event Action OnRequestSent;

        public GuestReschedulingRequestFormViewModel(int reservationId, User guest)
        {
            _guest = guest;
            _reservationId = reservationId;

            LoadReservationData();

            SendRequestCommand = new RelayCommand(SendRequest);
        }

        private void LoadReservationData()
        {
            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);

            AccommodationName = $"Accommodation: {accommodation.Name}";
            OldStart = reservation.CheckInDate;
            OldEnd = reservation.CheckOutDate;
            NewStart = OldStart;
            NewEnd = OldEnd;
        }

        private void SendRequest(object obj)
        {
            if (!ValidateDates()) return;
            
            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);

            var request = BuildReschedulingRequest(reservation, accommodation);

            _reschedulingRequestService.SubmitRequest(request);

            OnRequestSent?.Invoke();
        }
        
        private bool ValidateDates()
        {
            if (NewStart == null || NewEnd == null)
            {
                MessageBox.Show("Choose new start and end dates.");
                return false;
            }

            var newStart = NewStart.Value.Date;
            var newEnd = NewEnd.Value.Date;

            if (newStart > newEnd)
            {
                MessageBox.Show("Start date must be before end date.");
                return false;
            }

            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            var numberOfDays = (newEnd - newStart).Days + 1;

            if (numberOfDays < accommodation.MinReservationDays)
            {
                MessageBox.Show($"Minimum number of days for this accommodation is {accommodation.MinReservationDays}.");
                return false;
            }

            return true;
        }
        
        private ReschedulingRequest BuildReschedulingRequest(Reservation reservation, Accommodation accommodation)
        {
            return new ReschedulingRequest
            {
                Id = _reschedulingRequestService.GetNextId(),
                GuestId = _guest.Id,
                OwnerId = accommodation.OwnerId,
                ReservationId = reservation.Id,
                AccommodationId = accommodation.Id,
                OldStartDate = OldStart,
                OldEndDate = OldEnd,
                NewStartDate = NewStart.Value.Date,
                NewEndDate = NewEnd.Value.Date,
                Status = ReschedulingRequest.StatusType.OnHold,
                OwnersComment = "",
                SentAt = DateTime.Now
            };
        }
    }
}
