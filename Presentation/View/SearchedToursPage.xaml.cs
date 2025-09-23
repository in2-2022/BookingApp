using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Model; // ako ti treba trenutni korisnik

namespace BookingApp.Presentation.View;


public partial class SearchedToursPage : Page
{
    public SearchedToursPageViewModel ViewModel;
    
    private readonly User _currentUser;
 
    
    private readonly string _country;
    private readonly string _city;
    private readonly string _language;
    private readonly int? _numberOfPeople; // <- nullable int
    private readonly int? _duration;       // <- nullable int

    public SearchedToursPage(string country, string city, string language, int? numberOfPeople, int? duration)
    {
        InitializeComponent();

        _currentUser = new User();

        /*_country = country;
        _city = city;
        _language = language;
        _numberOfPeople = numberOfPeople;
        _duration = duration;*/

        /// Prosleđivanje parametara direktno u ViewModel
        //DataContext = new SearchedToursPageViewModel(country, city, language, numberOfPeople, duration);
        
        // Kreiraj ViewModel
        ViewModel = new SearchedToursPageViewModel(country, city, language, numberOfPeople, duration);
        
        // Postavi delegat *nakon InitializeComponent*, ali ne koristi NavigationService u konstruktoru ViewModel-a
        ViewModel.GoBackAction = () =>
        {
            // U runtime-u, NavigationService će biti inicijalizovan kada je Page već u Frame-u
            if (this.NavigationService != null && this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        };
        
        ViewModel.BookTourAction = tour =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new TourBooking(tour));
        };
        
        // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
        ViewModel.NavigateNotificationsAction = () =>
        {
            var notificationsPage = new TourNotificationPage();
            this.NavigationService?.Navigate(notificationsPage);
        };
        
        // Search dugme
        ViewModel.NavigateSearchAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new TouristOverview(_currentUser));
        };

        // Reservations dugme
        ViewModel.NavigateReservationsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new AllReservationsPage(_currentUser.Id));
        };

        // Feedback dugme
        ViewModel.NavigateFeedbackAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new CompletedToursPage(_currentUser));
        };

        // Requests dugme
        ViewModel.NavigateRequestsAction = () =>
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new MyRequestsPage(_currentUser));
        };

        
        

        DataContext = ViewModel;
        
    }
}

