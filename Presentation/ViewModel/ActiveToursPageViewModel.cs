/*using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;
    public class ActiveToursPageViewModel : ViewModelBase
    {
        private readonly int _touristId;
        private readonly TourRealizationService _tourRealizationService;
        private readonly TourService _tourService;
        
        private readonly NavigationService _navigationService;

        public ObservableCollection<TourRealizationDto> ActiveTours { get; set; }

        // Commands
        public ICommand JoinTourCommand { get; }
        public ICommand BackCommand { get; }

        public ActiveToursPageViewModel(int touristId, NavigationService navigationService)
        {
            _touristId = touristId;
            _tourRealizationService = new TourRealizationService();
            _tourService = new TourService();
            _navigationService = navigationService;

            ActiveTours = new ObservableCollection<TourRealizationDto>();
            JoinTourCommand = new RelayCommand(param => JoinTour(param));
            BackCommand = new RelayCommand(_ => GoBack());

            LoadActiveTours();
        }
        private void LoadActiveTours()
        {
            var activeTours = _tourRealizationService.GetActiveToursForTourist(_touristId);

            ActiveTours.Clear();

            foreach (var realization in activeTours)
            {
                var tour = _tourService.GetById(realization.TourId);
                if (tour == null) continue;

                var dto = new TourRealizationDto
                {
                    TourName = tour.Name,
                    Location = new BookingApp.Services.Dtos.Location
                    {
                        City = tour.Location.City,
                        Country = tour.Location.Country
                    },
                    Description = tour.Description,
                    CurrentKeyPointName = _tourRealizationService.GetCurrentKeyPointName(realization),
                    Original = realization
                };


                ActiveTours.Add(dto);
            }
        }

        private void JoinTour(object param)
        {
            if (param is not TourRealizationDto dto) return;

            var tourRealization = dto.Original;

            if (!tourRealization.StartVisitorsIds.Contains(_touristId))
            {
                tourRealization.StartVisitorsIds.Add(_touristId);
                _tourRealizationService.UpdateTourRealization(tourRealization);
                MessageBox.Show($"You joined tour: {dto.TourName}");
            }
            else
            {
                MessageBox.Show($"You have already joined the tour: {dto.TourName}");
            }

            ShowOtherVisitors(dto);
        }

        private void ShowOtherVisitors(TourRealizationDto dto)
        {
            var tourRealization = dto.Original;
            var presentVisitors = _tourRealizationService.GetPresentVisitors(tourRealization);
            var otherVisitors = presentVisitors.Where(id => id != _touristId).ToList();

            string message = otherVisitors.Count > 0
                ? $"Guide confirmed your presence on tour {dto.TourName}.\nOther tourists present: {string.Join(", ", otherVisitors.Select(id => $"Tourist #{id}"))}"
                : $"Guide confirmed your presence on tour {dto.TourName}.\nNo other tourists are present yet.";

            MessageBox.Show(message);
        }

        private void GoBack()
        {
            if (_navigationService != null && _navigationService.CanGoBack)
                _navigationService.GoBack();
        }

    }
*/

using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class ActiveToursPageViewModel : ViewModelBase
{
    // --- Lokalni DTO za prikaz ---
    public class ActiveTourDummy
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public string CurrentKeyPoint { get; set; }
    }

    // --- Kolekcija trenutno aktivnih tura ---
    private ObservableCollection<ActiveTourDummy> _activeTours;
    public ObservableCollection<ActiveTourDummy> ActiveTours
    {
        get => _activeTours;
        set => SetProperty(ref _activeTours, value);
    }

    // --- Komande ---
    public ICommand JoinTourCommand { get; }
    public ICommand BackCommand { get; }
    
    public ICommand NotificationsCommand { get; }
    
    public ICommand NavigateSearchCommand { get; set; }
    public ICommand NavigateReservationsCommand { get; set; }
    public ICommand NavigateFeedbackCommand { get; set; }
    public ICommand NavigateRequestsCommand { get; set; }
    
    // --- Action za navigaciju nazad ---
    public Action? BackAction { get; set; }
    
    public Action? NavigateSearchAction { get; set; }
    public Action? NavigateReservationsAction { get; set; }
    public Action? NavigateFeedbackAction { get; set; }
    public Action? NavigateRequestsAction { get; set; }
    
    public Action? NavigateNotificationsAction { get; set; }

    public ActiveToursPageViewModel()
    {
        // Inicijalizacija komandi
        JoinTourCommand = new RelayCommand(param => JoinTour(param));
        BackCommand = new RelayCommand(_ => BackAction?.Invoke());
        
        NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
        NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
        NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
        NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
        NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());

        // Popuni dummy podatke
        LoadDummyActiveTours();
    }

    private void LoadDummyActiveTours()
    {
        ActiveTours = new ObservableCollection<ActiveTourDummy>
        {
            new ActiveTourDummy
            {
                Name = "Belgrade City Tour",
                City = "Belgrade",
                Country = "Serbia",
                Description = "Explore the main landmarks of Belgrade with a local guide.",
                CurrentKeyPoint = "Kalemegdan Fortress"
            },
            new ActiveTourDummy
            {
                Name = "Wine Tasting",
                City = "Novi Sad",
                Country = "Serbia",
                Description = "Taste the best wines of the region in local vineyards.",
                CurrentKeyPoint = "Wine Cellar #3"
            },
            new ActiveTourDummy
            {
                Name = "Historic Novi Sad Walk",
                City = "Novi Sad",
                Country = "Serbia",
                Description = "Walk through historic streets and learn local history.",
                CurrentKeyPoint = "Petrovaradin Fortress"
            },
            new ActiveTourDummy
            {
                Name = "Danube River Cruise",
                City = "Belgrade",
                Country = "Serbia",
                Description = "Relax on a scenic cruise along the Danube river.",
                CurrentKeyPoint = "Brankov Bridge"
            },
            new ActiveTourDummy
            {
                Name = "Belgrade Nightlife Experience",
                City = "Belgrade",
                Country = "Serbia",
                Description = "Discover the best bars and nightclubs in Belgrade.",
                CurrentKeyPoint = "Skadarlija Street"
            }
        };
    }

    private void JoinTour(object param)
    {
        if (param is not ActiveTourDummy tour) return;
        // Samo dummy poruka jer nemamo servis
        System.Windows.MessageBox.Show($"You joined the tour: {tour.Name}");
    }

    
}

