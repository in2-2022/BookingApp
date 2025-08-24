using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel;

public class SearchAccommodationViewModel: BaseViewModel
{
    private readonly AccommodationService _accommodationService;
        private readonly ReservationService _reservationService;
        private readonly User _loggedInUser;

        public string Name { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public Accommodation.AccommodationType? Type { get; set; }
        
        public Array AccommodationTypes { get; } = Enum.GetValues(typeof(Accommodation.AccommodationType));

        private int? _guests;
        public int? Guests
        {
            get => _guests;
            set { _guests = value; OnPropertyChanged(); }
        }
        private int? _days;
        public int? Days
        {
            get => _days;
            set { _days = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Accommodation> _results;
        public ObservableCollection<Accommodation> Results
        {
            get => _results;
            set { _results = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand ViewAllCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand ShowAllImagesCommand { get; }
        
        public ICommand IncreaseGuestsCommand { get; }
        public ICommand DecreaseGuestsCommand { get; }
        public ICommand IncreaseDaysCommand { get; }
        public ICommand DecreaseDaysCommand { get; }

        public SearchAccommodationViewModel(User loggedInUser, AccommodationService accommodationService, ReservationService reservationService)
        {
            _loggedInUser = loggedInUser;
            _accommodationService = accommodationService;
            _reservationService = reservationService;

            //Results = new ObservableCollection<Accommodation>(_accommodationService.GetAll());
            Results = new ObservableCollection<Accommodation>();

            SearchCommand = new RelayCommand(_ => Search());
            ViewAllCommand = new RelayCommand(_ => ViewAll());
            BookCommand = new RelayCommand(Book, CanBook);
            ShowAllImagesCommand = new RelayCommand(ShowAllImages);
            
            // Komande za + i -
            IncreaseGuestsCommand = new RelayCommand(_ => Guests = (Guests ?? 0) + 1);
            DecreaseGuestsCommand = new RelayCommand(_ => { if ((Guests ?? 0) > 1) Guests--; });

            IncreaseDaysCommand = new RelayCommand(_ => Days = (Days ?? 0) + 1);
            DecreaseDaysCommand = new RelayCommand(_ => { if ((Days ?? 0) > 1) Days--; });
        }
        
        private void ShowAllImages(object parameter)
        {
            if (parameter is Accommodation acc)
            {
                var page = new AccommodationImagesPage
                {
                    DataContext = new AccommodationImagesPageViewModel(acc)
                };

                if (page.DataContext is AccommodationImagesPageViewModel vm)
                {
                    vm.OnRequestNavigation += p =>
                    {
                        // Back navigacija: vrati na SearchAccommodationPage
                        GuestOverview.MainFrameInstance.GoBack();
                    };
                }

                GuestOverview.MainFrameInstance.Navigate(page);
            }
        }

        private void Search()
        {
            var results = _accommodationService.SearchAccommodation(Name, Country, City, Type, Guests, Days);

            Results = new ObservableCollection<Accommodation>(results);

            if (!Results.Any())
            {
                System.Windows.MessageBox.Show("No accommodations found matching your criteria.", "Search Results");
            }
            
            ClearInputs();
            
        }

        private void ViewAll()
        {
            Results = new ObservableCollection<Accommodation>(_accommodationService.GetAll());
            ClearInputs();
        }
        
        private void ClearInputs()
        {
            Name = string.Empty;
            Country = string.Empty;
            City = string.Empty;
            Type = null;
            Guests = null;
            Days = null;

            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Country));
            OnPropertyChanged(nameof(City));
            OnPropertyChanged(nameof(Type));
            OnPropertyChanged(nameof(Guests));
            OnPropertyChanged(nameof(Days));
        }


        private bool CanBook(object parameter) => parameter is Accommodation;

        private void Book(object parameter)
        {
            if (_loggedInUser == null || _loggedInUser.Role != User.UserRole.Guest)
            {
                System.Windows.MessageBox.Show("You must be logged in as a guest to book an accommodation.");
                return;
            }

            if (parameter is Accommodation acc)
            {
                var bookingPage = new BookingPage(acc, _loggedInUser, _reservationService);
                GuestOverview.MainFrameInstance.Navigate(bookingPage);
            }
        }
    }
    
