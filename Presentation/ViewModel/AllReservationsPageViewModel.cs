using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class AllReservationsPageViewModel : ViewModelBase
    {
        // --- Kolekcija rezervacija ---
        private ObservableCollection<TourReservationDummy> _reservations;
        public ObservableCollection<TourReservationDummy> TourReservations
        {
            get => _reservations;
            set => SetProperty(ref _reservations, value);
        }

        private readonly User _currentUser;

        // --- Komande ---
        public ICommand NavigateBackCommand { get; }
        public ICommand NotificationsCommand { get; }
        public ICommand MakeReservationCommand { get; }
        public ICommand GenerateReportCommand { get; }
        
        public ICommand NavigateActiveToursCommand { get; }  

        public ICommand NavigateSearchCommand { get; }
        public ICommand NavigateReservationsCommand { get; }
        public ICommand NavigateFeedbackCommand { get; }
        public ICommand NavigateRequestsCommand { get; }

        // --- Akcije za navigaciju ---
        public Action? NavigateBackAction { get; set; }
        public Action? NavigateNotificationsAction { get; set; }
        public Action? NavigateMakeReservationAction { get; set; }
        public Action? GenerateReportAction { get; set; }
        
        public Action? NavigateActiveToursAction { get; set; } 

        public Action? NavigateSearchAction { get; set; }
        public Action? NavigateReservationsAction { get; set; }
        public Action? NavigateFeedbackAction { get; set; }
        public Action? NavigateRequestsAction { get; set; }

        public AllReservationsPageViewModel(User currentUser)
        {
            _currentUser = currentUser;

            // Inicijalizacija kolekcije rezervacija (dummy podaci za sada)
            TourReservations = new ObservableCollection<TourReservationDummy>
            {
                new TourReservationDummy
                {
                    Name = "Belgrade City Tour",
                    City = "Belgrade",
                    Country = "Serbia",
                    DurationInHours = 4,
                    Language = "English",
                    DateTime = DateTime.Now.AddDays(2)
                },
                new TourReservationDummy
                {
                    Name = "Wine Tasting",
                    City = "Novi Sad",
                    Country = "Serbia",
                    DurationInHours = 3,
                    Language = "French",
                    DateTime = DateTime.Now.AddDays(5)
                },
                new TourReservationDummy
                {
                    Name = "Historic Novi Sad Walk",
                    City = "Novi Sad",
                    Country = "Serbia",
                    DurationInHours = 2,
                    Language = "English",
                    DateTime = DateTime.Now.AddDays(1)
                },
                new TourReservationDummy
                {
                    Name = "Danube River Cruise",
                    City = "Belgrade",
                    Country = "Serbia",
                    DurationInHours = 5,
                    Language = "German",
                    DateTime = DateTime.Now.AddDays(3)
                },
                new TourReservationDummy
                {
                    Name = "Serbian Traditional Cuisine Tour",
                    City = "Nis",
                    Country = "Serbia",
                    DurationInHours = 4,
                    Language = "English",
                    DateTime = DateTime.Now.AddDays(7)
                },
                new TourReservationDummy
                {
                    Name = "Belgrade Nightlife Experience",
                    City = "Belgrade",
                    Country = "Serbia",
                    DurationInHours = 3,
                    Language = "English",
                    DateTime = DateTime.Now.AddDays(4)
                },
                new TourReservationDummy
                {
                    Name = "Fruska Gora Hiking Trip",
                    City = "Sremski Karlovci",
                    Country = "Serbia",
                    DurationInHours = 6,
                    Language = "Serbian",
                    DateTime = DateTime.Now.AddDays(6)
                },
                
                new TourReservationDummy
                {
                Name = "Colosseum Guided Tour",
                City = "Rome",
                Country = "Italy",
                Language = "English",
                DurationInHours = 2,
                DateTime = DateTime.Now.AddDays(6)
                }
                
            };


            // Komande
            NavigateBackCommand = new RelayCommand(_ => NavigateBackAction?.Invoke());
            NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());
            MakeReservationCommand = new RelayCommand(_ => NavigateMakeReservationAction?.Invoke());
            GenerateReportCommand = new RelayCommand(_ => GenerateReportAction?.Invoke());
            NavigateActiveToursCommand = new RelayCommand(_ => NavigateActiveToursAction?.Invoke());
            

            NavigateSearchCommand = new RelayCommand(_ => NavigateSearchAction?.Invoke());
            NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
            NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
            NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());
        }
    }

    // Dummy model rezervacije (ako ga već nemaš u svom projektu)
    public class TourReservationDummy
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int DurationInHours { get; set; }
        public string Language { get; set; }
        public DateTime DateTime { get; set; }
    }

