using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel
{
    public class AccommodationImagesPageViewModel : BaseViewModel
    {
        private readonly Accommodation _accommodation;

        public string Name => _accommodation.Name;
        public string Location => $"{_accommodation.City}, {_accommodation.Country}";
        public string AccommodationType => _accommodation.Type.ToString();
        public int MaxNumOfGuests => _accommodation.MaxGuestsNumber;
        public int MinNumOfDays => _accommodation.MinReservationDays;
        public ObservableCollection<string> ImagePaths { get; } = new();

        public ICommand BackCommand { get; }

        public event Action<Page> OnRequestNavigation;

        public AccommodationImagesPageViewModel(int accommodationId)
        {
            AccommodationService _accommodationService = new AccommodationService();
            _accommodation = _accommodationService.GetById(accommodationId);

            // Dodaj sve slike u ObservableCollection
            foreach (var img in _accommodation.ImagePaths)
                ImagePaths.Add(img);

            BackCommand = new RelayCommand(_ => OnRequestNavigation?.Invoke(null));
        }
    }
}