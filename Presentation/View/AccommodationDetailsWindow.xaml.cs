using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Repository;

namespace BookingApp.Presentation.View
{
    public partial class AccommodationDetailsWindow : Window, INotifyPropertyChanged
    {
        private readonly AccommodationStatisticsService _accommodationStatisticsService;
        private readonly AccommodationService _accommodationService;
        private readonly UserRepository _userRepository;
        private readonly ObservableCollection<Accommodation> _accommodations;
        private readonly User _owner;

        public Accommodation Accommodation { get; set; }

        public ObservableCollection<AccommodationYearStatisticDto> YearStatistics { get; set; } = new();
        public ObservableCollection<AccommodationStatisticMonthDto> MonthStatistics { get; set; } = new();

        private AccommodationYearStatisticDto _selectedYearStatistic;
        public AccommodationYearStatisticDto SelectedYearStatistic
        {
            get => _selectedYearStatistic;
            set
            {
                _selectedYearStatistic = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedYearText));
            }
        }

        public string SelectedYearText => SelectedYearStatistic != null ? $"Monthly Statistics for {SelectedYearStatistic.Year}" : "";

        public AccommodationDetailsWindow(Accommodation accommodation, ObservableCollection<Accommodation> allAccommodations)
        {
            InitializeComponent();
            Accommodation = accommodation;
            _accommodations = allAccommodations;
            _accommodationStatisticsService = new AccommodationStatisticsService();
            _accommodationService = new AccommodationService();
            _userRepository = new UserRepository();
            
            _owner = _userRepository.GetById(accommodation.OwnerId);

            DataContext = this;
            Loaded += Window_Loaded;

            LoadYearStatistics(accommodation.Id);
            
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void LoadYearStatistics(int accommodationId)
        {
            YearStatistics.Clear();

            var stats = _accommodationStatisticsService.GetReservationStatisticsByYear(accommodationId);
            if (stats == null || stats.Count == 0) return;

            var occupancyRates = new Dictionary<int, double>();
            double maxOccupancy = 0;

            foreach (var (year, data) in stats)
            {
                double occupancyRate = _accommodationStatisticsService.GetOccupancyRateYear(accommodationId, year);
                occupancyRates[year] = occupancyRate;

                if (occupancyRate > maxOccupancy)
                    maxOccupancy = occupancyRate;
            }

            foreach (var (year, data) in stats)
            {
                double occupancyRate = occupancyRates[year];
                bool isMostOccupied = Math.Abs(occupancyRate - maxOccupancy) < 0.0001;

                YearStatistics.Add(new AccommodationYearStatisticDto(
                    year,
                    data.TotalReservations,
                    data.CancelledReservations,
                    data.MovedReservations,
                    occupancyRate,
                    isMostOccupied
                ));
            }
        }


        private void ShowMonthDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is AccommodationYearStatisticDto yearDto)
            {
                // Otvori novi prozor za mesece
                var monthWindow = new AccommodationStatisticsMonth(Accommodation, yearDto.Year);
                monthWindow.ShowDialog();
            }
        }
        
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowPopularityRecommendation();
        }

        private void ShowPopularityRecommendation()
        {
            bool isMostPopular = _accommodationStatisticsService.IsMostPopularAccommodation(Accommodation.OwnerId, Accommodation.Id);
            bool isLeastPopular = _accommodationStatisticsService.IsLeastPopularAccommodation(Accommodation.OwnerId, Accommodation.Id);

            if (isMostPopular)
            {
                RecommendationBanner.Visibility = Visibility.Visible;
                RecommendationText.Text = "This location is very popular! The system recommends adding a new accommodation here.";
                AddAccommodationButton.Visibility = Visibility.Visible;
                CloseAccommodationButton.Visibility = Visibility.Collapsed;
            }
            else if (isLeastPopular)
            {
                RecommendationBanner.Visibility = Visibility.Visible;
                RecommendationText.Text = "This location is not popular. The system recommends closing this accommodation.";
                AddAccommodationButton.Visibility = Visibility.Collapsed;
                CloseAccommodationButton.Visibility = Visibility.Visible;
            }
            else
            {
                RecommendationBanner.Visibility = Visibility.Collapsed;
                AddAccommodationButton.Visibility = Visibility.Collapsed;
                CloseAccommodationButton.Visibility = Visibility.Collapsed;
            }
        }

        private void OnAddAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var addNewAccommodationWindow = new AddAccommodationPage(_owner, _accommodations, Accommodation.CityCountry);
            addNewAccommodationWindow.ShowDialog();
        }

        private void OnCloseAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "The system suggests closing this accommodation. Are you sure?",
                "Close Accommodation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _accommodationService.CloseAccommodation(Accommodation);
                MessageBox.Show("Accommodation has been closed successfully.");
                ShowPopularityRecommendation(); // da se sakrije banner
                this.Close();
            }
        }


        
        

    }
}
