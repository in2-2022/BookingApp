using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Commands;
using System;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestRequestsPageViewModel : BaseViewModel
    {
        private readonly User _guest;
        private readonly ReschedulingRequestService _reschedulingRequestService;

        public ObservableCollection<GuestReschedulingRequestDto> Requests { get; set; }

        public ICommand RefreshCommand { get; }

        public GuestRequestsPageViewModel(User guest, ReschedulingRequestService reschedulingRequestService)
        {
            _guest = guest;
            _reschedulingRequestService = reschedulingRequestService;

            Requests = new ObservableCollection<GuestReschedulingRequestDto>();
            LoadRequests();

            RefreshCommand = new RelayCommand(_ => LoadRequests());
        }

        private void LoadRequests()
        {
            Requests.Clear();
            var requests = _reschedulingRequestService.GetAllRequestsForGuestView(_guest.Id);
            foreach (var r in requests)
            {
                Requests.Add(r);
            }
        }
    }

    // DTO za prikaz u DataGrid-u (ako već nije)
    public class ReschedulingRequestView
    {
        public string AccommodationName { get; set; }
        public string RequestedDates { get; set; }
        public string Status { get; set; }
        public string OwnersComment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}