using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Commands;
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
        
        // --- Back navigacija ---
        public ICommand BackCommand { get; }
        public Action? BackAction { get; set; }

        public ObservableCollection<TourTrackingDto> ActiveTrackings
        {
            get => _activeTrackings;
            private set => SetProperty(ref _activeTrackings, value);
        }

        public ActiveToursViewModel()
        { 
        }

        public ActiveToursViewModel(int touristId)
        {
            _tourService = new TourService();
            _visitorService = new VisitorService();
            _trackingService = new TourTrackingService();

            //LoadActiveTrackings(user);
            
            // Komanda za back
            BackCommand = new RelayCommand(_ => BackAction?.Invoke());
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