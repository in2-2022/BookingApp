using System.Collections.ObjectModel;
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
