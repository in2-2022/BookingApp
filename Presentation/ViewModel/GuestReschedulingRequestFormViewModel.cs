using System;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Forms;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Domain.Model;
using BookingApp.Commands;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestReschedulingRequestFormViewModel : ViewModelBase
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
            set { if (SetProperty(ref _newStart, value))
            {
                ValidateDates();
            } }
        }

        private DateTime? _newEnd;
        public DateTime? NewEnd
        {
            get => _newEnd;
            set { if (SetProperty(ref _newEnd, value))
            {
                ValidateDates();
            } }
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
            if (HasErrors) { System.Windows.MessageBox.Show("Please fix the validation errors before continuing(they are highlighted in red).", 
                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;}
            
            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);

            var request = BuildReschedulingRequest(reservation, accommodation);
            var question = System.Windows.Forms.MessageBox.Show(
                "Are You sure You want to send this request.",
                "Request Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (question == DialogResult.Yes)
            {
                _reschedulingRequestService.SubmitRequest(request);

                OnRequestSent?.Invoke();
                
            }

        }
        
        
        
        private void ValidateDates()
        {
            ClearErrors(nameof(NewEnd));
            ClearErrors(nameof(NewStart));
            if (NewStart == null || NewStart==OldStart)
            {
                AddError(nameof(NewStart), "Please choose a new start date.");
                return;
            }
            if (NewEnd == null  || NewEnd == OldEnd)
            {
                AddError(nameof(NewEnd), "Please choose a new end date.");
                return;
            }
            if (NewStart.HasValue)
            {
                if (NewStart < DateTime.Today)
                    AddError(nameof(NewStart), "Start date cannot be in the past.");
            }

            if (NewEnd.HasValue)
            {
                if (NewEnd < DateTime.Today)
                    AddError(nameof(NewEnd), "End date cannot be in the past.");
            }
            if (NewStart != null && NewEnd < NewStart)
            {
                AddError(nameof(NewEnd), "End date must be after start date.");
                return;
            }

            var newStart = NewStart.Value.Date;
            var newEnd = NewEnd.Value.Date;

            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            if (NewStart != null && NewEnd != null)
            {
                var days = (NewEnd.Value - NewStart.Value).Days;
                if (days < accommodation.MinReservationDays)
                {
                    AddError(nameof(NewEnd), $"Minimum stay is {accommodation.MinReservationDays} days.");
                }
            }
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
