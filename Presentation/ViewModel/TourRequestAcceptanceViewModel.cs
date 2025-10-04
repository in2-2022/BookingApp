using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Commands;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using KeyPoint = BookingApp.Model.KeyPoint;

namespace BookingApp.ViewModels
{
    public class TourRequestAcceptanceViewModel : ViewModelBase
    {
        private readonly TourRequestService _tourRequestService;
        private readonly TourService _tourService;
        private readonly TourTrackingService _tourTrackingService;
        private readonly TourNotificationService _tourNotificationService;
        private readonly TourReservationService _tourReservationService;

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

        private Language? _selectedLanguage;
        public Language? SelectedLanguage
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

        private DateTime? _selectedDate;
        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
            }
        }

        private int _selectedHour;
        public int SelectedHour
        {
            get => _selectedHour;
            set
            {
                if (value >= 0 && value <= 23)
                {
                    _selectedHour = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _selectedMinute;
        public int SelectedMinute
        {
            get => _selectedMinute;
            set
            {
                if (value >= 0 && value <= 59)
                {
                    _selectedMinute = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<string> AvailableLocations { get; set; }
        public ObservableCollection<Language> AvailableLanguages { get; set; }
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
            _tourNotificationService = new TourNotificationService();
            
            var tourRepo = Injector.CreateInstance<ITourRepository>();
            var reservationRepo = Injector.CreateInstance<ITourReservationRepository>();
            _tourReservationService = new TourReservationService(tourRepo, reservationRepo);

            AvailableLocations = new ObservableCollection<string>(_tourRequestService.GetAllLocations());
            
            AvailableLanguages = new ObservableCollection<Language>(
                Enum.GetValues(typeof(Language))
                    .Cast<Language>()
                    .Where(l => l != Language.Any)
                    .OrderBy(l => l.ToString())
            );
            
            FilteredRequests = new ObservableCollection<TourRequestViewModel>();
            ApprovableRequests = new ObservableCollection<TourRequestViewModel>();

            TourDuration = 2.0; 
            SelectedDate = DateTime.Now.Date;
            SelectedHour = 9;
            SelectedMinute = 0;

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
                _selectedLanguage?.ToString(),
                _startDate,
                _endDate);

            FilteredRequests.Clear();
            foreach (var request in filtered)
            {
                FilteredRequests.Add(new TourRequestViewModel(request));
            }

            ErrorMessage = $"Found {filtered.Count} tour requests matching filters.";
        }

        private DateTime GetSelectedDateTime()
        {
            if (!SelectedDate.HasValue)
                return DateTime.Now;

            return SelectedDate.Value.Date
                .AddHours(SelectedHour)
                .AddMinutes(SelectedMinute);
        }

        private void CheckApprovableRequests()
        {
            if (!SelectedDate.HasValue)
            {
                ErrorMessage = "Please select a date.";
                return;
            }

            var selectedDateTime = GetSelectedDateTime();
            var approvable = _tourRequestService.GetApprovableRequests(selectedDateTime, TourDuration);
            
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
                ErrorMessage = $"Found {approvable.Count} tour(s) you can accept at {selectedDateTime:dd.MM.yyyy HH:mm}.";
            }
        }

        private bool CanApprove()
        {
            return SelectedRequest != null && SelectedDate.HasValue;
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

            if (!SelectedDate.HasValue)
            {
                ErrorMessage = "Please select a date and time.";
                return false;
            }

            var selectedDateTime = GetSelectedDateTime();

            var success = _tourRequestService.ApproveTourRequest(
                requestViewModel.Id, 
                selectedDateTime, 
                TourDuration);

            if (success)
            {
                var createdTour = CreateTourFromRequest(requestViewModel, selectedDateTime);
                
                if (createdTour != null)
                {
                    CreateTourTracking(requestViewModel, createdTour, selectedDateTime);
                    
                    var reservationCreated = CreateTourReservation(requestViewModel, createdTour);
                    
                    _tourNotificationService.SendTourAcceptedNotification(
                        requestViewModel.TouristId, 
                        createdTour.Id, 
                        selectedDateTime);
                    
                    if (reservationCreated)
                    {
                        ErrorMessage = $"Tour request approved! Tour '{createdTour.Name}' created successfully at {selectedDateTime:dd.MM.yyyy HH:mm}. Reservation created and notification sent to tourist.";
                    }
                    else
                    {
                        ErrorMessage = $"Tour request approved! Tour '{createdTour.Name}' created successfully at {selectedDateTime:dd.MM.yyyy HH:mm}. Notification sent, but reservation creation failed.";
                    }
                }
                else
                {
                    ErrorMessage = "Tour request approved, but failed to create tour.";
                }
                
                return true;
            }
            else
            {
                ErrorMessage = "Failed to approve tour. The selected time is outside the request date range or you have a scheduling conflict.";
                return false;
            }
        }

        private Tour CreateTourFromRequest(TourRequestViewModel requestViewModel, DateTime startDateTime)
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
                    StartDateTime = new List<DateTime> { startDateTime },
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

        private void CreateTourTracking(TourRequestViewModel requestViewModel, Tour tour, DateTime startDateTime)
        {
            try
            {
                var keyPoints = tour.KeyPoints.Select(kpName => new KeyPoint(kpName)).ToList();
                
                var startVisitorsIds = new List<int> { requestViewModel.TouristId };
                
                var tracking = new TourTracking(
                    tourId: tour.Id,
                    maxVisitorCount: tour.MaxNumberOfTourists,
                    isActive: false,
                    keyPoints: keyPoints,
                    currentKeyPointName: keyPoints[0].KeyPointName,
                    startDateTime: startDateTime,
                    startVisitorsIds: startVisitorsIds
                );

                _tourTrackingService.Save(tracking);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error creating tour tracking: {ex.Message}";
            }
        }

        private bool CreateTourReservation(TourRequestViewModel requestViewModel, Tour tour)
        {
            try
            {
                var reservation = new TourReservation
                {
                    TourRealizationId = tour.Id,
                    TouristId = requestViewModel.TouristId,
                    VisitorCount = requestViewModel.PeopleCount,
                    VisitorsIds = new List<int> { requestViewModel.TouristId },
                    CreatedAt = DateTime.Now,
                    Status = "Confirmed"
                };

                _tourReservationService.Save(reservation);
                return true;
            }
            catch (Exception ex)
            {
                ErrorMessage += $" Error creating reservation: {ex.Message}";
                return false;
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