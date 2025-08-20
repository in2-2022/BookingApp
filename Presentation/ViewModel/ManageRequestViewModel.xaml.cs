using System;
using System.ComponentModel;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel
{
    public class ManageRequestViewModel : INotifyPropertyChanged
    {
        private readonly ReservationService _reservationService;
        private readonly UserService _userService;
        private readonly AccommodationService _accommodationService;
        private string _comment;
        private ReschedulingRequest.StatusType _status;

        public ReschedulingRequest Request { get; }

        public ManageRequestViewModel(ReschedulingRequest request, ReservationService reservationService)
        {
            Request = request;
            _reservationService = reservationService;
            _userService = new UserService();
            _accommodationService = new AccommodationService();

            _comment = request.OwnersComment;
            _status = request.Status;
        }

        public int GuestId => Request.GuestId;

        public string GuestName => _userService.GetGuestNameById(GuestId);

        public int AccommodationId => Request.AccommodationId;

        public string AccommodationName => _accommodationService.GetAccommodationNameById(AccommodationId);

        public int ManageRequestId => Request.Id;

        public string Comment
        {
            get => _comment;
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    Request.OwnersComment = value; // update original model
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }

        public ReschedulingRequest.StatusType Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    Request.Status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        public DateTime OriginalStartDate
        {
            get
            {
                var res = _reservationService.GetReservationById(Request.ReservationId);
                return res?.CheckInDate ?? DateTime.MinValue;
            }
        }

        public DateTime OriginalEndDate
        {
            get
            {
                var res = _reservationService.GetReservationById(Request.ReservationId);
                return res?.CheckOutDate ?? DateTime.MinValue;
            }
        }

        public DateTime NewStartDate => Request.NewStartDate;
        public DateTime NewEndDate => Request.NewEndDate;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
