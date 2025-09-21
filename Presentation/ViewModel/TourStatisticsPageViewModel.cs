/*using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.ViewModels;
using LiveCharts;
using LiveCharts.Wpf;

namespace BookingApp.Presentation.ViewModel
{
    public class TourStatisticsViewModel : ViewModelBase
    {
        private readonly int _touristId;
        private readonly TourRequestService _service;

        public ICommand BackCommand { get; }
        public Action? GoBackAction { get; set; }

        public ObservableCollection<int> AvailableYears { get; set; }
        private int? _selectedYear;
        public int? SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged(nameof(SelectedYear));
                LoadStatistics();
            }
        }

        // Charts
        public SeriesCollection AcceptanceSeries { get; set; }
        public SeriesCollection RequestsByLanguageSeries { get; set; }
        public SeriesCollection RequestsByLocationSeries { get; set; }

        public List<Axis> LanguageAxisX { get; set; }
        public List<Axis> LocationAxisX { get; set; }
        public List<Axis> AxisY { get; set; }

        public string AveragePeopleText { get; set; }

        public TourStatisticsViewModel(int touristId)
        {
            _touristId = touristId;
            _service = new TourRequestService();

            BackCommand = new RelayCommand(_ => GoBackAction?.Invoke());

            var allRequests = _service.GetByTouristId(_touristId)
                                      .Where(r => !(r is TourRequest)) // samo obične ture
                                      .ToList();

            AvailableYears = new ObservableCollection<int>(allRequests
                .Select(r => r.Date.Year)
                .Distinct()
                .OrderBy(y => y));

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var requests = _service.GetByTouristId(_touristId)
                                   .Where(r => !(r is ComplexTourRequest))
                                   .ToList();

            if (SelectedYear.HasValue)
                requests = requests.Where(r => r.Date.Year == SelectedYear.Value).ToList();

            // Accepted vs Rejected
            var accepted = requests.Count(r => r.Status == "Accepted");
            var rejected = requests.Count(r => r.Status != "Accepted");

            AcceptanceSeries = new SeriesCollection
            {
                new PieSeries { Title = "Accepted", Values = new ChartValues<int> { accepted } },
                new PieSeries { Title = "Rejected", Values = new ChartValues<int> { rejected } }
            };

            // By language
            var byLang = requests.GroupBy(r => r.Language)
                                 .Select(g => new { Language = g.Key, Count = g.Count() })
                                 .ToList();

            RequestsByLanguageSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Requests",
                    Values = new ChartValues<int>(byLang.Select(x => x.Count))
                }
            };
            LanguageAxisX = new List<Axis>
            {
                new Axis { Labels = byLang.Select(x => x.Language).ToList() }
            };

            // By location
            var byLoc = requests.GroupBy(r => r.Location.City + ", " + r.Location.Country)
                                .Select(g => new { Loc = g.Key, Count = g.Count() })
                                .ToList();

            RequestsByLocationSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Requests",
                    Values = new ChartValues<int>(byLoc.Select(x => x.Count))
                }
            };
            LocationAxisX = new List<Axis>
            {
                new Axis { Labels = byLoc.Select(x => x.Loc).ToList() }
            };

            // Common Y axis
            AxisY = new List<Axis>
            {
                new Axis { Title = "Number of Requests" }
            };

            // Average people
            var acceptedRequests = requests.Where(r => r.Status == "Accepted").ToList();
            if (acceptedRequests.Any())
            {
                var avg = acceptedRequests.Average(r => r.NumberOfPeople);
                AveragePeopleText = $"Average people per accepted request: {avg:F2}";
            }
            else
            {
                AveragePeopleText = "No accepted requests.";
            }

            OnPropertyChanged(nameof(AcceptanceSeries));
            OnPropertyChanged(nameof(RequestsByLanguageSeries));
            OnPropertyChanged(nameof(RequestsByLocationSeries));
            OnPropertyChanged(nameof(LanguageAxisX));
            OnPropertyChanged(nameof(LocationAxisX));
            OnPropertyChanged(nameof(AxisY));
            OnPropertyChanged(nameof(AveragePeopleText));
        }
    }
}
*/