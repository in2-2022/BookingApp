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
        private readonly AccommodationService _accommodationService;
        private readonly ReservationService _reservationService;
        private readonly ReschedulingRequestService _reschedulingRequestService;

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

        public GuestReschedulingRequestFormViewModel(int reservationId, User guest,
            AccommodationService accommodationService, ReservationService reservationService,
            ReschedulingRequestService reschedulingRequestService)
        {
            _guest = guest;
            _reservationId = reservationId;
            _accommodationService = accommodationService;
            _reservationService = reservationService;
            _reschedulingRequestService = reschedulingRequestService;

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
            if (NewStart == null || NewEnd == null)
            {
                MessageBox.Show("Choose new start and end dates.");
                return;
            }

            var newStart = NewStart.Value.Date;
            var newEnd = NewEnd.Value.Date;

            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            var numberOfDays = (newEnd - newStart).Days + 1;

            if (newStart > newEnd)
            {
                MessageBox.Show("Start date must be before end date.");
                return;
            }

            if (numberOfDays < accommodation.MinReservationDays)
            {
                MessageBox.Show($"Minimum number of days for this accommodation is {accommodation.MinReservationDays}.");
                return;
            }

            var request = new ReschedulingRequest
            {
                Id = _reschedulingRequestService.GetNextId(),
                GuestId = _guest.Id,
                OwnerId = accommodation.OwnerId,
                ReservationId = reservation.Id,
                AccommodationId = accommodation.Id,
                OldStartDate = OldStart,
                OldEndDate = OldEnd,
                NewStartDate = newStart,
                NewEndDate = newEnd,
                Status = ReschedulingRequest.StatusType.OnHold,
                OwnersComment = "",
                SentAt = DateTime.Now
            };

            _reschedulingRequestService.SubmitRequest(request);

            OnRequestSent?.Invoke();
        }
    }
}
