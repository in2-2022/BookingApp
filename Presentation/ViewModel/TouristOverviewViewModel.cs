using System;
using System.Windows;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Commands;
using BookingApp.Presentation.View;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel
{
    public class TouristOverviewViewModel : ViewModelBase
    {

        // Polja za pretragu
        private string _country;

        public string Country
        {
            get => _country;
            set => SetProperty(ref _country, value);
        }

        private string _city;

        public string City
        {
            get => _city;
            set => SetProperty(ref _city, value);
        }

        private string _language;

        public string Language
        {
            get => _language;
            set => SetProperty(ref _language, value);
        }

        private int _numberOfPeople;

        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set => SetProperty(ref _numberOfPeople, value);
        }

        private int _duration;

        public int Duration
        {
            get => _duration;
            set => SetProperty(ref _duration, value);
        }

        // Komande
        public ICommand SearchCommand { get; }
        public ICommand ViewAllToursCommand { get; }
        
        public ICommand NavigateRequestsCommand { get; set; }

        // Navigacija
        public Action NavigateToAllToursAction { get; set; }

        public Action<SearchParameters>? NavigateToSearchedToursAction { get; set; }
        
        public Action? NavigateRequestsAction { get; set; }

        public TouristOverviewViewModel()
        {
            SearchCommand = new RelayCommand(_ => SearchTours());
            ViewAllToursCommand = new RelayCommand(_ => NavigateToAllToursAction?.Invoke());
            NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());
        }

        private void SearchTours()
        {
            // Provera da li je barem jedan parametar unet
            if (string.IsNullOrWhiteSpace(Country) &&
                string.IsNullOrWhiteSpace(City) &&
                string.IsNullOrWhiteSpace(Language) &&
                NumberOfPeople == 0 &&
                Duration == 0)
            {
                MessageBox.Show("Please enter at least one search parameter.", "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Pripremi objekat SearchParameters
            var parameters = new SearchParameters
            {
                Country = Country,
                City = City,
                Language = Language,
                NumberOfPeople = NumberOfPeople > 0 ? (int?)NumberOfPeople : null,
                Duration = Duration 
            };

            // Navigiraj na SearchedToursPage sa parametrima
            NavigateToSearchedToursAction?.Invoke(parameters);
            
            /*if (page.DataContext is WhereverWheneverViewModel vm)
            {
                vm.OnRequestNavigation += p =>
                {
                    // Back navigacija: vrati na WW
                    GuestOverview.MainFrameInstance.GoBack();
                };
            }*/
        }


    }

    // Metoda za dohvat prijavljenog korisnika
    /*public User GetCurrentUser()
    {
        return (Application.Current.MainWindow as MainWindow)?.CurrentUser;
    }*/


    public class SearchParameters
    {
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Language { get; set; }
        public int? NumberOfPeople { get; set; }
        public int? Duration { get; set; }
    }


}







/*private readonly User _user;

public TouristOverviewViewModel(User user)
{
    _user = user;

    // Navigacija
    SearchCommand = new RelayCommand(_ => SearchAction?.Invoke());
    ViewAllToursCommand = new RelayCommand(_ => NavigateToAllToursAction?.Invoke());
    NotificationsCommand = new RelayCommand(_ => NotificationsAction?.Invoke());

    NavigateSearchCommand = new RelayCommand(_ => SearchAction?.Invoke());
    NavigateReservationsCommand = new RelayCommand(_ => ReservationsAction?.Invoke());
    NavigateFeedbackCommand = new RelayCommand(_ => FeedbackAction?.Invoke());
    NavigateRequestsCommand = new RelayCommand(_ => NavigateToRequestsAction?.Invoke());
}

// Polja sa vezom za TextBox
public string Country { get; set; }
public string City { get; set; }
public string Language { get; set; }
public string NumberOfPeople { get; set; }
public string Duration { get; set; }

// Komande
public ICommand SearchCommand { get; }
public ICommand ViewAllToursCommand { get; }
public ICommand NotificationsCommand { get; }

public ICommand NavigateSearchCommand { get; }
public ICommand NavigateReservationsCommand { get; }
public ICommand NavigateFeedbackCommand { get; }
public ICommand NavigateRequestsCommand { get; }

// Voice input komande (za mikrofone)
public ICommand VoiceInputCountryCommand => new RelayCommand(_ => Country = "Spoken Country");
public ICommand VoiceInputCityCommand => new RelayCommand(_ => City = "Spoken City");
public ICommand VoiceInputLanguageCommand => new RelayCommand(_ => Language = "Spoken Language");
public ICommand VoiceInputPeopleCommand => new RelayCommand(_ => NumberOfPeople = "1");
public ICommand VoiceInputDurationCommand => new RelayCommand(_ => Duration = "1 day");

// Delegati za navigaciju
public Action SearchAction { get; set; }

public Action NavigateToAllToursAction  { get; set; }
public Action NotificationsAction { get; set; }
public Action ReservationsAction { get; set; }
public Action FeedbackAction { get; set; }
public Action NavigateToRequestsAction { get; set; }*/


