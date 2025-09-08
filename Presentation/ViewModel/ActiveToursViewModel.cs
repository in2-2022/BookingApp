using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Services;
using BookingApp.Model;

namespace BookingApp.ViewModels
{
    public class ActiveToursViewModel : ViewModelBase
    {
        private ObservableCollection<TourTrackingDto> _activeTrackings;

        private readonly TourTrackingService _trackingService;
        private readonly TourService _tourService;
        private readonly VisitorService _visitorService;

        public ObservableCollection<TourTrackingDto> ActiveTrackings
        {
            get => _activeTrackings;
            private set => SetProperty(ref _activeTrackings, value);
        }

        public ActiveToursViewModel()
        { 
        }

        public ActiveToursViewModel(User user)
        {
            _tourService = new TourService();
            _visitorService = new VisitorService();
            _trackingService = new TourTrackingService();

            LoadActiveTrackings(user);
        }

        private void LoadActiveTrackings(User user)
        {
            var activeTrackings = _trackingService.GetActiveByStartId(user.Id);
            
            ActiveTrackings = new ObservableCollection<TourTrackingDto>(
                activeTrackings.Select(realization => CreateDtoFromTracking(realization))
            );
        }

        private TourTrackingDto CreateDtoFromTracking(TourTracking realization)
        {
            var dto = new TourTrackingDto(realization.Id);

            return dto;
        }
    }
}