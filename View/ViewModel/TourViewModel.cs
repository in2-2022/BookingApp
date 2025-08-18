using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Commands;
using System.Windows.Documents;
using System.Collections.Generic;
using System.Printing;
using BookingApp.View;
using System.Windows;
using System.Windows.Navigation;

namespace BookingApp.ViewModels
{
    public class TourViewModel : ViewModelBase
    {
        private Tour _tour;
        private int _selectedNumberOfTourists;
        private DateTime? _selectedDateTime;

        private readonly TourTrackingService _trackingService;

        public TourViewModel(Tour tour)
        {
            _trackingService = new TourTrackingService();
            _tour = tour;
            _selectedNumberOfTourists = 1;
            AvailableDates = _trackingService.GetAvailableDatesForTour(tour.Id);
            TooltipService = TooltipService.Instance;
            TooltipService.ShowTooltips += DisplayTooltips;
        }

        public int Id => _tour.Id;
        public string Name => _tour.Name;
        public Location Location => _tour.Location;
        public Language Language => _tour.Language;
        public double DurationInHours => _tour.DurationInHours;

        public string Description => _tour.Description;

        public string DescriptionShort => _tour.Description.Substring(0, 160) + "...";

        public int MaxTourists => _tour.MaxNumberOfTourists;

        public List<string> KeyPoints => _tour.KeyPoints;

        public List<DateTime> StartDateTime => _tour.StartDateTime;

        public List<DateTime> AvailableDates { get; private set; }

        public DateTime? SelectedDateTime
        {
            get => _selectedDateTime;
            set
            {
                if (SetProperty(ref _selectedDateTime, value))
                {
                    OnPropertyChanged(nameof(SelectedDateTime));
                    if(SelectedNumberOfTourists > 1)
                        CheckAndDisplayInsufficientSpotsMessage();
                }
            }
        }

        public string FullKeypoints => string.Join(" - ", KeyPoints);

        public List<string> Images => _tour.Images;


        public int SelectedNumberOfTourists
        {
            get => _selectedNumberOfTourists;
            set
            {
                if (SetProperty(ref _selectedNumberOfTourists, value))
                {
                    CheckAndDisplayInsufficientSpotsMessage();
                }
            }
        }

        public ICommand IncreaseTouristsCommand => new RelayCommand(_ => IncreaseTourists());
        public ICommand DecreaseTouristsCommand => new RelayCommand(_ => DecreaseTourists());

        private void IncreaseTourists()
        {
            SelectedNumberOfTourists += 1;
        }

        private void DecreaseTourists()
        {
            if (SelectedNumberOfTourists > 1)
                SelectedNumberOfTourists -= 1;
        }

        private bool TryGetTracking(out TourTracking tracking)
        {
            tracking = null;
            if (SelectedDateTime.HasValue)
            {
                tracking = _trackingService.GetByTourIdAndDate(_tour.Id, SelectedDateTime.Value);
                return tracking != null && _trackingService.GetAvailableSpots(tracking) >= SelectedNumberOfTourists;
            }
            return false;
        }

        private void DisplayTooltips()
        {
            // Raise an event to notify the View to display all tooltips
            RequestDisplayTooltips?.Invoke();
        }
        public event Action RequestDisplayTooltips;
        public TooltipService TooltipService { get; set; }

        private void CheckAndDisplayInsufficientSpotsMessage()
        {
            if (_tour != null && SelectedDateTime.HasValue)
            {
                int availableSpots =
                    _trackingService.GetAvailableSpots(
                        _trackingService.GetByTourIdAndDate(_tour.Id, SelectedDateTime.Value));
                if (SelectedNumberOfTourists > availableSpots)
                {
                    Console.WriteLine("There is not enough spots!");

                }
            }
        }

    }
}
