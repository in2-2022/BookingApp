using System.ComponentModel;
using BookingApp.Model;
using BookingApp.Services;
using System.Collections.Generic;
using System;

namespace BookingApp.ViewModels
{
    internal class TourStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly TourTrackingService _tourTrackingService;
        private readonly VisitorService _visitorService;
        private List<TourTracking> _endedTours;
        private TourTracking _mostVisitedTour;
        private List<int> _allYears;
        private int _selectedYear;
        private int[] _selectedTourStatistics;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public List<TourTracking> EndedTours
        {
            get => _endedTours;
            set
            {
                if (_endedTours != value)
                {
                    _endedTours = value;
                    OnPropertyChanged(nameof(EndedTours));
                }
            }
        }

        public TourTracking MostVisitedTour
        {
            get => _mostVisitedTour;
            set
            {
                if (_mostVisitedTour != value)
                {
                    _mostVisitedTour = value;
                    OnPropertyChanged(nameof(MostVisitedTour));
                }
            }
        }

        public List<int> AllYears
        {
            get => _allYears;
            set
            {
                if (_allYears != value)
                {
                    _allYears = value;
                    OnPropertyChanged(nameof(AllYears));
                }
            }
        }

        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear != value)
                {
                    _selectedYear = value;
                    OnPropertyChanged(nameof(SelectedYear));
                    GetMostVisitedTourByYear();
                }
            }
        }

        public int[] SelectedTourStatistics
        {
            get => _selectedTourStatistics;
            set
            {
                if (_selectedTourStatistics != value)
                {
                    _selectedTourStatistics = value;
                    OnPropertyChanged(nameof(SelectedTourStatistics));
                }
            }
        }

        public TourStatisticsViewModel()
        {
            _tourTrackingService = new TourTrackingService();
            _visitorService = new VisitorService();
            EndedTours = _tourTrackingService.GetAllEnded();
            GetMostVisitedTour();
            GetAvaiableYears();
        }

        public void GetMostVisitedTour()
        {
            MostVisitedTour = _tourTrackingService.GetMostVisitedTour();
        }

        public void GetAvaiableYears()
        {
            AllYears = new List<int>();
            foreach (var tour in EndedTours)
                if (!AllYears.Contains(tour.StartDateTime.Year))
                    AllYears.Add(tour.StartDateTime.Year);
        }

        public void GetMostVisitedTourByYear()
        {
            MostVisitedTour = _tourTrackingService.GetMostVisitedTourByYear(new DateTime(SelectedYear, 1, 1));
        }

        public void ChooseTour(TourTracking tourTracking)
        {
            SelectedTourStatistics = new int[3];
            foreach (var id in tourTracking.StartVisitorsIds)
            {
                var visitor = _visitorService.GetById(id);
                if (visitor.Age < 18)
                    SelectedTourStatistics[0] += 1;
                else if (visitor.Age < 50)
                    SelectedTourStatistics[1] += 1;
                else
                    SelectedTourStatistics[2] += 1;
            }
            OnPropertyChanged(nameof(SelectedTourStatistics)); 
        }
    }
}