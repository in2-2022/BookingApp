using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class MyRequestsPageViewModel : ViewModelBase
    {
        // Dummy klase za prikaz u UI
        public class TourRequestDummy
        {
            public string Name { get; set; } = "";
            public string Country { get; set; } = "";
            public string City { get; set; } = "";
            public int Duration { get; set; }
            public int AvailableSpots { get; set; }
            public string Language { get; set; } = "";
            public string Status { get; set; } = "";
        }

        public class ComplexTourRequestDummy
        {
            public string Name { get; set; } = "";
            public string Country { get; set; } = "";
            public string City { get; set; } = "";
            public int Duration { get; set; }
            public string Language { get; set; } = "";
            public ObservableCollection<TourRequestDummy> Parts { get; set; } = new ObservableCollection<TourRequestDummy>();
        }

        // Kolekcije za binding
        public ObservableCollection<TourRequestDummy> Requests { get; set; } = new();
        public ObservableCollection<ComplexTourRequestDummy> ComplexRequests { get; set; } = new();

        // Commands
        public ICommand CreateNewRequestCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand NavigateToStatisticsCommand { get; }
        public ICommand ShowAllPartsCommand { get; }
        
        public ICommand NavigateSearchCommand { get; set; }
        public ICommand NavigateReservationsCommand { get; set; }
        public ICommand NavigateFeedbackCommand { get; set; }
        public ICommand NavigateRequestsCommand { get; set; }

        // Delegati za navigaciju
        public Action? NavigateToCreateRequest { get; set; }
        public Action? GoBackAction { get; set; }
        public Action? NavigateToStatisticsAction { get; set; }
        public Action<ComplexTourRequestDummy>? NavigateToComplexTourPage { get; set; }
        
        public Action? NavigateSearchAction { get; set; }
        public Action? NavigateReservationsAction { get; set; }
        public Action? NavigateFeedbackAction { get; set; }
        public Action? NavigateRequestsAction { get; set; }

        public MyRequestsPageViewModel(int touristId)
        {
           // NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
            NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
            NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
            NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
            NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());

            
            // Dummy podaci za obične ture
            Requests.Add(new TourRequestDummy
            {
                Name = "City Highlights",
                Country = "Italy",
                City = "Rome",
                Duration = 3,
                Language = "English",
                AvailableSpots = 5,
                Status = "Accepted"
            });
            Requests.Add(new TourRequestDummy
            {
                Name = "Museum Tour",
                Country = "France",
                City = "Paris",
                Duration = 2,
                Language = "French",
                AvailableSpots = 3,
                Status = "Pending"
            });

            // Dummy podaci za kompleksne ture
            var complex1 = new ComplexTourRequestDummy
            {
                Name = "European Combo Tour",
                Country = "Multiple",
                City = "Multiple",
                Duration = 10,
                Language = "English"
            };
            complex1.Parts.Add(new TourRequestDummy { Name = "Paris Day Trip", City = "Paris", Country = "France", Duration = 2, Language = "English" });
            complex1.Parts.Add(new TourRequestDummy { Name = "Rome Sightseeing", City = "Rome", Country = "Italy", Duration = 3, Language = "English" });

            var complex2 = new ComplexTourRequestDummy
            {
                Name = "Mediterranean Adventure",
                Country = "Multiple",
                City = "Multiple",
                Duration = 7,
                Language = "Spanish"
            };
            complex2.Parts.Add(new TourRequestDummy { Name = "Barcelona Highlights", City = "Barcelona", Country = "Spain", Duration = 2, Language = "Spanish" });
            complex2.Parts.Add(new TourRequestDummy { Name = "Athens Tour", City = "Athens", Country = "Greece", Duration = 3, Language = "Spanish" });

            ComplexRequests.Add(complex1);
            ComplexRequests.Add(complex2);

            // Commands
            CreateNewRequestCommand = new RelayCommand(_ => NavigateToCreateRequest?.Invoke());
            BackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
            NavigateToStatisticsCommand = new RelayCommand(_ => NavigateToStatisticsAction?.Invoke());
            ShowAllPartsCommand = new RelayCommand(param =>
            {
                if (param is ComplexTourRequestDummy complex)
                    NavigateToComplexTourPage?.Invoke(complex);
            });
        }
    }
}

























/*using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class MyRequestsPageViewModel : ViewModelBase
    {
        private readonly int _touristId;
        private readonly TourRequestService _service;

        public ObservableCollection<TourRequest> Requests { get; set; }

        // Commands
        public ICommand CreateNewRequestCommand { get; }
        public ICommand BackCommand { get; }
        
        public ICommand NavigateToStatisticsCommand { get; }

        // Delegati za navigaciju, postavljeni iz Page-a
        public Action? NavigateToCreateRequest { get; set; }
        public Action? GoBackAction { get; set; }
        
        public Action? NavigateToStatisticsAction { get; set; }

        public MyRequestsPageViewModel(int touristId)
        {
            _touristId = touristId;
            _service = new TourRequestService();

            Requests = new ObservableCollection<TourRequest>(_service.GetByTouristId(_touristId));

            CreateNewRequestCommand = new RelayCommand(_ => NavigateToCreateRequest?.Invoke());
            BackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
            NavigateToStatisticsCommand = new RelayCommand(_ => NavigateToStatisticsAction?.Invoke());
        }

        public void RefreshRequests()
        {
            Requests.Clear();
            foreach (var req in _service.GetByTouristId(_touristId))
                Requests.Add(req);
        }
    }
*/

