using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.ViewModels;
using LiveCharts;
using LiveCharts.Wpf;

namespace BookingApp.Presentation.ViewModel
{
    public class TourStatisticsPageViewModel : ViewModelBase
    {
        // --- Komanda za dugme nazad ---
        public ICommand BackCommand { get; }

        public Action? BackAction { get; set; }

        // --- Filter ---
        public ObservableCollection<int> AvailableYears { get; set; }
        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                SetProperty(ref _selectedYear, value);
                LoadStatisticsForYear(value); // učitaj podatke za izabranu godinu
            }
        }

        // --- Podaci za prikaz ---
        public SeriesCollection AcceptanceSeries { get; set; }
        public SeriesCollection RequestsByLanguageSeries { get; set; }
        public SeriesCollection RequestsByLocationSeries { get; set; }

        public string[] LanguageAxisX { get; set; }
        public string[] LocationAxisX { get; set; }

        public string AveragePeopleText { get; set; }

        public Func<double, string> AxisY { get; set; }

        public TourStatisticsPageViewModel()
        {
            BackCommand = new RelayCommand(_ => BackAction?.Invoke());

            // Primer podataka
            AvailableYears = new ObservableCollection<int> { 2023, 2024, 2025 };
            SelectedYear = 2025;

            AxisY = value => value.ToString("N0");

            AcceptanceSeries = new SeriesCollection();
            RequestsByLanguageSeries = new SeriesCollection();
            RequestsByLocationSeries = new SeriesCollection();

            LanguageAxisX = new[] { "English", "Spanish", "French" };
            LocationAxisX = new[] { "Paris", "London", "Rome" };

            AveragePeopleText = "3.5";

            // Učitaj testne podatke
            LoadStatisticsForYear(SelectedYear);
        }

        private void LoadStatisticsForYear(int year)
        {
            // --- Pie chart acceptance ---
            AcceptanceSeries.Clear();
            AcceptanceSeries.Add(new PieSeries { Title = "Accepted", Values = new ChartValues<double> { 20 }, DataLabels = true });
            AcceptanceSeries.Add(new PieSeries { Title = "Rejected", Values = new ChartValues<double> { 5 }, DataLabels = true });

            // --- Bar chart by language ---
            RequestsByLanguageSeries.Clear();
            RequestsByLanguageSeries.Add(new ColumnSeries
            {
                Title = "Requests",
                Values = new ChartValues<double> { 10, 5, 8 }
            });

            // --- Bar chart by location ---
            RequestsByLocationSeries.Clear();
            RequestsByLocationSeries.Add(new ColumnSeries
            {
                Title = "Requests",
                Values = new ChartValues<double> { 7, 10, 6 }
            });

            // --- Average people ---
            AveragePeopleText = "3.5";
        }
    }
}
