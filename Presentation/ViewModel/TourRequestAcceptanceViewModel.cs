using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Commands;
using BookingApp.Model;
using KeyPoint = BookingApp.Model.KeyPoint;

namespace BookingApp.ViewModels
{
    public class TourRequestAcceptanceViewModel : ViewModelBase
    {
        private readonly TourRequestService _tourRequestService;
        private readonly TourService _tourService;
        private readonly TourTrackingService _tourTrackingService;

        private string _selectedLocation;
        public string SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                _selectedLocation = value;
                OnPropertyChanged();
            }
        }

        private int? _numberOfTourists;
        public int? NumberOfTourists
        {
            get => _numberOfTourists;
            set
            {
                _numberOfTourists = value;
                OnPropertyChanged();
            }
        }

        private string _selectedLanguage;
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                _selectedLanguage = value;
                OnPropertyChanged();
            }
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> AvailableLocations { get; set; }
        public ObservableCollection<string> AvailableLanguages { get; set; }
        public ObservableCollection<TourRequestViewModel> FilteredRequests { get; set; }
        public ObservableCollection<TourRequestViewModel> ApprovableRequests { get; set; }

        private TourRequestViewModel _selectedRequest;
        public TourRequestViewModel SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
            }
        }

        private DateTime _selectedDateTime;
        public DateTime SelectedDateTime
        {
            get => _selectedDateTime;
            set
            {
                _selectedDateTime = value;
                OnPropertyChanged();
            }
        }

        private double _tourDuration;
        public double TourDuration
        {
            get => _tourDuration;
            set
            {
                _tourDuration = value;
                OnPropertyChanged();
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand FilterCommand { get; set; }
        public ICommand CheckAvailabilityCommand { get; set; }
        public ICommand ApproveCommand { get; set; }
        public ICommand ClearFiltersCommand { get; set; }

        public TourRequestAcceptanceViewModel()
        {
            _tourRequestService = new TourRequestService();
            _tourService = new TourService();
            _tourTrackingService = new TourTrackingService();

            AvailableLocations = new ObservableCollection<string>(_tourRequestService.GetAllLocations());
            AvailableLanguages = new ObservableCollection<string>(_tourRequestService.GetAllLanguages());
            FilteredRequests = new ObservableCollection<TourRequestViewModel>();
            ApprovableRequests = new ObservableCollection<TourRequestViewModel>();

            TourDuration = 2.0; 
            SelectedDateTime = DateTime.Now;

            InitializeCommands();
            LoadAllRequests();
        }

        private void InitializeCommands()
        {
            FilterCommand = new RelayCommand(param => ApplyFilters());
            CheckAvailabilityCommand = new RelayCommand(param => CheckApprovableRequests());
            ApproveCommand = new RelayCommand(param => ApproveSelectedRequest(), param => CanApprove());
            ClearFiltersCommand = new RelayCommand(param => ClearFilters());
        }

        private void LoadAllRequests()
        {
            var requests = _tourRequestService.GetByStatus(TourRequestStatus.OnHold);
            FilteredRequests.Clear();
            foreach (var request in requests)
            {
                FilteredRequests.Add(new TourRequestViewModel(request));
            }
        }

        private void ApplyFilters()
        {
            var filtered = _tourRequestService.GetFilteredRequests(
                _selectedLocation,
                _numberOfTourists,
                _selectedLanguage,
                _startDate,
                _endDate);

            FilteredRequests.Clear();
            foreach (var request in filtered)
            {
                FilteredRequests.Add(new TourRequestViewModel(request));
            }

            ErrorMessage = $"Found {filtered.Count} tour requests matching filters.";
        }

        private void CheckApprovableRequests()
        {
            if (SelectedDateTime == default)
            {
                ErrorMessage = "Please select a date and time.";
                return;
            }

            var approvable = _tourRequestService.GetApprovableRequests(SelectedDateTime, TourDuration);
            
            ApprovableRequests.Clear();
            foreach (var request in approvable)
            {
                ApprovableRequests.Add(new TourRequestViewModel(request));
            }

            if (!approvable.Any())
            {
                ErrorMessage = "No approvable tours found. You may have a scheduling conflict at this time.";
            }
            else
            {
                ErrorMessage = $"Found {approvable.Count} tour(s) you can accept at the selected time.";
            }
        }

        private bool CanApprove()
        {
            return SelectedRequest != null && SelectedDateTime != default;
        }

        private void ApproveSelectedRequest()
        {
            if (!CanApprove())
            {
                ErrorMessage = "Please select a tour request and a date/time.";
                return;
            }

            var success = ApproveTourRequest(SelectedRequest);
            
            if (success)
            {
                ApplyFilters();
                CheckApprovableRequests();
            }
        }

        public bool ApproveTourRequest(TourRequestViewModel requestViewModel)
        {
            if (requestViewModel == null)
            {
                ErrorMessage = "Please select a tour request.";
                return false;
            }

            if (SelectedDateTime == default)
            {
                ErrorMessage = "Please select a date and time.";
                return false;
            }

            var success = _tourRequestService.ApproveTourRequest(
                requestViewModel.Id, 
                SelectedDateTime, 
                TourDuration);

            if (success)
            {
                var createdTour = CreateTourFromRequest(requestViewModel);
                
                if (createdTour != null)
                {
                    CreateTourTracking(requestViewModel, createdTour);
                    ErrorMessage = $"Tour request approved! Tour '{createdTour.Name}' created successfully.";
                }
                else
                {
                    ErrorMessage = "Tour request approved, but failed to create tour.";
                }
                
                return true;
            }
            else
            {
                ErrorMessage = "Failed to approve tour. Check date range and guide availability.";
                return false;
            }
        }

        private Tour CreateTourFromRequest(TourRequestViewModel requestViewModel)
        {
            try
            {
                var language = ParseLanguage(requestViewModel.Language);

                var tour = new Tour
                {
                    Name = $"{requestViewModel.City} Tour - {requestViewModel.Description}",
                    Location = new Location(requestViewModel.City, requestViewModel.Country),
                    Description = requestViewModel.Description,
                    Language = language,
                    MaxNumberOfTourists = requestViewModel.PeopleCount,
                    KeyPoints = new List<string> { "Meeting Point", "Main Attraction", "Final Stop" },
                    StartDateTime = new List<DateTime> { SelectedDateTime },
                    DurationInHours = TourDuration,
                    Images = new List<string> { "default_tour.jpg" }
                };

                _tourService.AddTour(tour);
                return tour;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error creating tour: {ex.Message}";
                return null;
            }
        }

        private void CreateTourTracking(TourRequestViewModel requestViewModel, Tour tour)
        {
            try
            {
                var keyPoints = tour.KeyPoints.Select(kpName => new KeyPoint(kpName)).ToList();
                
                var tracking = new TourTracking(
                    tourId: tour.Id,
                    maxVisitorCount: tour.MaxNumberOfTourists,
                    isActive: false,
                    keyPoints: keyPoints,
                    currentKeyPointName: keyPoints[0].KeyPointName,
                    startDateTime: SelectedDateTime,
                    startVisitorsIds: new List<int>() 
                );

                _tourTrackingService.Save(tracking);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error creating tour tracking: {ex.Message}";
            }
        }

        private Language ParseLanguage(string languageString)
        {
            if (Enum.TryParse<Language>(languageString, true, out var language))
            {
                return language;
            }

            switch (languageString.ToLower())
            {
                case "english": return Language.English;
                case "spanish": return Language.Spanish;
                case "russian": return Language.Russian;
                case "french": return Language.French;
                case "german": return Language.German;
                case "italian": return Language.Italian;
                case "mandarin": return Language.Mandarin;
                case "hindi": return Language.Hindi;
                case "serbian": return Language.Serbian;
                default: return Language.English;
            }
        }

        public void ClearFilters()
        {
            SelectedLocation = null;
            NumberOfTourists = null;
            SelectedLanguage = null;
            StartDate = null;
            EndDate = null;
            LoadAllRequests();
            ErrorMessage = "Filters cleared. Showing all pending requests.";
        }
    }

    public class TourRequestViewModel : ViewModelBase
    {
        private readonly TourRequest _request;

        public TourRequestViewModel(TourRequest request)
        {
            _request = request;
        }

        public int Id => _request.Id;
        public int TouristId => _request.TouristId;
        public string City => _request.City;
        public string Country => _request.Country;
        public string Location => $"{_request.City}, {_request.Country}";
        public string Description => _request.Description;
        public string Language => _request.Language;
        public int PeopleCount => _request.PeopleCount;
        public string PeopleInfo => _request.PeopleInfo;
        public DateTime StartDate => _request.StartDate;
        public DateTime EndDate => _request.EndDate;
        public string DateRange => $"{_request.StartDate:dd.MM.yyyy} - {_request.EndDate:dd.MM.yyyy}";
        public string Status => _request.Status.ToString();

        public string DisplayInfo => $"{Location} | {Language} | {PeopleCount} people | {DateRange}";

        public TourRequest GetModel() => _request;
    }
}