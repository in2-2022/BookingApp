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
        
        public ICommand NavigateFeedbackCommand { get; set; }
        
        public ICommand NavigateReservationsCommand { get; set; }
        
        public ICommand NotificationsCommand { get; set; }

        // Navigacija
        public Action NavigateToAllToursAction { get; set; }

        public Action<SearchParameters>? NavigateToSearchedToursAction { get; set; }
        
        public Action? NavigateRequestsAction { get; set; }
        
        public Action? NavigateFeedbackAction { get; set; }
        
        public Action? NavigateReservationsAction { get; set; }
        
        public Action? NavigateNotificationsAction { get; set; }

        public TouristOverviewViewModel()
        {
            SearchCommand = new RelayCommand(_ => SearchTours());
            ViewAllToursCommand = new RelayCommand(_ => NavigateToAllToursAction?.Invoke());
            NavigateRequestsCommand = new RelayCommand(_ => NavigateRequestsAction?.Invoke());
            NavigateFeedbackCommand = new RelayCommand(_ => NavigateFeedbackAction?.Invoke());
            NavigateReservationsCommand = new RelayCommand(_ => NavigateReservationsAction?.Invoke());
            NotificationsCommand = new RelayCommand(_ => NavigateNotificationsAction?.Invoke());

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




