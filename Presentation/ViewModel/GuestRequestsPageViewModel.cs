using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Commands;
using System;
using System.Linq;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestRequestsPageViewModel : ViewModelBase
    {
        private readonly User _guest;
        private readonly ReschedulingRequestService _reschedulingRequestService = new ReschedulingRequestService();
        private readonly AccommodationService _accommodationService = new AccommodationService();

        public ObservableCollection<GuestReschedulingRequestDto> Requests { get; set; }
        public ObservableCollection<GuestReschedulingRequestDto> FilteredRequests { get; set; }

        public ObservableCollection<string> StatusFilters { get; } =
            new ObservableCollection<string> { "All", "OnHold", "Accepted", "Declined" };
        public ICommand FilterByStatusCommand { get; }
        
        private bool _isAllSelected = true;
        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                if (SetProperty(ref _isAllSelected, value))
                {
                    if (value) ApplyFilter("All");
                }
            }
        }

        private bool _isOnHoldSelected;
        public bool IsOnHoldSelected
        {
            get => _isOnHoldSelected;
            set
            {
                if (SetProperty(ref _isOnHoldSelected, value))
                {
                    if (value) ApplyFilter("OnHold");
                }
            }
        }

        private bool _isAcceptedSelected;
        public bool IsAcceptedSelected
        {
            get => _isAcceptedSelected;
            set
            {
                if (SetProperty(ref _isAcceptedSelected, value))
                {
                    if (value) ApplyFilter("Accepted");
                }
            }
        }

        private bool _isDeclinedSelected;
        public bool IsDeclinedSelected
        {
            get => _isDeclinedSelected;
            set
            {
                if (SetProperty(ref _isDeclinedSelected, value))
                {
                    if (value) ApplyFilter("Declined");
                }
            }
        }


        public ICommand RefreshCommand { get; }
       private string _selectedStatusFilter = "All";
        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                if (SetProperty(ref _selectedStatusFilter, value))
                {
                    ApplyFilter(value);
                }
            }
        } 
        

        public GuestRequestsPageViewModel(User guest)
        {
            _guest = guest;

            Requests = new ObservableCollection<GuestReschedulingRequestDto>();
            FilteredRequests = new ObservableCollection<GuestReschedulingRequestDto>();
            LoadRequests();

            RefreshCommand = new RelayCommand(_ => LoadRequests());
            FilterByStatusCommand = new RelayCommand(param =>
            {
                SelectFilter(param?.ToString() ?? "All");
            });

        }
        
        private void SelectFilter(string status)
        {
            IsAllSelected = status == "All";
            IsOnHoldSelected = status == "OnHold";
            IsAcceptedSelected = status == "Accepted";
            IsDeclinedSelected = status == "Declined";
        }


        private void LoadRequests()
        {
            Requests.Clear();
            var requests = _reschedulingRequestService.GetAllRequestsForGuestView(_guest.Id).OrderByDescending(r=> r.CreatedAt);
            foreach (var r in requests)
            {
                //var accommodation = _accommodationService.GetById(r.AccommodationId);
                //var firstImage = accommodation.ImagePaths.FirstOrDefault();
                Requests.Add(r);
            }
            ApplyFilter("All");
        }
        
        private void ApplyFilter(string status)
        {
            FilteredRequests.Clear();

            var filtered = Requests.AsEnumerable();

            if (status != "All")
            {
                filtered = filtered.Where(r => r.Status == status);
            }

            foreach (var r in filtered)
            {
                FilteredRequests.Add(r);
            }
        }
    }
    
}