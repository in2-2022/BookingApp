using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

 public class SearchTourPageViewModel : ViewModelBase
    {
        private readonly TourRepository _repo;
        private readonly TourService _tourService;

        public User LoggedInUser { get; set; }

        // Input properties
        private string _city;
        public string City
        {
            get => _city;
            set => SetProperty(ref _city, value);
        }

        private string _country;
        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
        }

        private double? _duration;
        public double? Duration
        {
            get => _duration;
            set => SetProperty(ref _duration, value);
        }

        private Language? _selectedLanguage;
        public Language? SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        private int? _guests;
        public int? Guests
        {
            get => _guests;
            set => SetProperty(ref _guests, value);
        }

        // Tours list
        private ObservableCollection<Tour> _tours;
        public ObservableCollection<Tour> Tours
        {
            get => _tours;
            set => SetProperty(ref _tours, value);
        }

        // Selected tour
        private Tour _selectedTour;
        public Tour SelectedTour
        {
            get => _selectedTour;
            set => SetProperty(ref _selectedTour, value);
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand ViewAllCommand { get; }
        public ICommand ReserveCommand { get; }
        public ICommand BackCommand { get; }
        
        // Navigacija bottom bar
        public ICommand NavigateRequestsCommand { get; set; }
        public ICommand NavigateFeedbackCommand { get; set; }
        public ICommand NavigateReservationsCommand { get; set; }
        public ICommand NotificationsCommand { get; set; }
        
        // Delegati za navigaciju
        public Action? NavigateToAllToursAction { get; set; }
        public Action<SearchParameters>? NavigateToSearchedToursAction { get; set; }
        public Action? NavigateRequestsAction { get; set; }
        public Action? NavigateFeedbackAction { get; set; }
        public Action? NavigateReservationsAction { get; set; }
        public Action? NavigateNotificationsAction { get; set; }


        
        public SearchTourPageViewModel(User loggedInUser)
        {
            LoggedInUser = loggedInUser;
            _repo = new TourRepository();
            _tourService = new TourService();

            Tours = new ObservableCollection<Tour>();

            SearchCommand = new RelayCommand(_ => Search());
            ViewAllCommand = new RelayCommand(_ => ViewAll());
            ReserveCommand = new RelayCommand(_ => Reserve());
            BackCommand = new RelayCommand(_ => GoBack());
            
            // Bottom navigation
            NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());
            NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
            NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
            NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());

        }

        private void Search()
        {
            var results = _repo.SearchTours(City, Country, Duration, SelectedLanguage, Guests);

            Tours.Clear();
            foreach (var tour in results)
                Tours.Add(tour);

            if (results.Count == 0)
            {
                MessageBox.Show("No tours found matching your criteria.", "Search Results",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            ClearInputs();
        }

        private void ViewAll()
        {
            Tours.Clear();
            foreach (var tour in _repo.GetAll())
                Tours.Add(tour);

            if (Tours.Count == 0)
            {
                MessageBox.Show("No tours available.", "Search Results",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Reserve()
        {
            if (SelectedTour != null)
            {
                var bookingPage = new TourBooking(SelectedTour);
                {
                    LoggedInUser = this.LoggedInUser;
                };
                Application.Current.Windows[0].Content = bookingPage;
            }
            else
            {
                MessageBox.Show("Izaberite turu pre rezervacije.", "Upozorenje",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void GoBack()
        {
            var navService = System.Windows.Navigation.NavigationService.GetNavigationService(
                Application.Current.Windows[0].Content as DependencyObject);
            if (navService != null && navService.CanGoBack)
                navService.GoBack();
        }

        private void ClearInputs()
        {
            City = string.Empty;
            Country = string.Empty;
            Duration = null;
            SelectedLanguage = null;
            Guests = null;
        }
        public class SearchParameters
        {
            public string? Country { get; set; }
            public string? City { get; set; }
            public string? Language { get; set; }
            public int? NumberOfPeople { get; set; }
            public int? Duration { get; set; }
        }
    }