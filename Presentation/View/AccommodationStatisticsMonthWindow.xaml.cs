using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.Presentation.View
{
    public partial class AccommodationStatisticsMonth : Window, INotifyPropertyChanged
    {
        private readonly AccommodationStatisticsService _accommodationStatisticsService;

        public ObservableCollection<AccommodationStatisticMonthDto> MonthStatistics { get; set; } = new();
        public string SelectedYearText { get; set; }

        public AccommodationStatisticsMonth(Accommodation accommodation, int year)
        {
            InitializeComponent();
            _accommodationStatisticsService = new AccommodationStatisticsService();
            SelectedYearText = $"Monthly Statistics for {year}";
            DataContext = this;

            LoadMonthStatistics(accommodation.Id, year);
        }

        private void LoadMonthStatistics(int accommodationId, int year)
        {
            MonthStatistics.Clear();
            var stats = _accommodationStatisticsService.GetReservationStatisticsByMonth(accommodationId, year);

            // pronađi max occupancy rate
            double maxOccupancy = 0;
            foreach (var monthEntry in stats)
            {
                double occupancyRate = _accommodationStatisticsService.GetOccupancyRateMonth(accommodationId, year, monthEntry.Key);
                if (occupancyRate > maxOccupancy)
                    maxOccupancy = occupancyRate;
            }

            // dodaj u MonthStatistics
            foreach (var monthEntry in stats)
            {
                double occupancyRate = _accommodationStatisticsService.GetOccupancyRateMonth(accommodationId, year, monthEntry.Key);
                bool isMostOccupied = occupancyRate == maxOccupancy;

                MonthStatistics.Add(new AccommodationStatisticMonthDto(
                    monthEntry.Value.TotalReservations,
                    monthEntry.Value.CancelledReservations,
                    monthEntry.Value.MovedReservations,
                    monthEntry.Key,
                    occupancyRate,
                    isMostOccupied
                ));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
