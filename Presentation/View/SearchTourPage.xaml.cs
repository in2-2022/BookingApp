using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;


namespace BookingApp.Presentation.View
{
    public partial class SearchTourPage : Page
    {
        private TourRepository _repo;

        public User LoggedInUser { get; set; }

        public SearchTourPage()
        {
            InitializeComponent();
            _repo = new TourRepository();
        }
        
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            // Get input values
         
            string city = CityInput.Text;
            string country = CountryInput.Text;
            
            double? duration = double.TryParse(DurationInput.Text, out var m) ? m : null;
            
            Language? language = null;

            if (TypeComboBox.SelectedItem is ComboBoxItem item &&
                Enum.TryParse(item.Content.ToString(), out Language parsedLanguage))
            {
                language = parsedLanguage;
            }


            int? tourists = int.TryParse(GuestsInput.Text, out var g) ? g : null;

            // Perform search
            var results = _repo.SearchTours(city, country, duration, language, tourists);

            // Bind results to list
            ResultsListView.ItemsSource = results;

            // If no results found, show a message
            if (results.Count == 0)
            {
                MessageBox.Show("No tours found matching your criteria.", "Search Results", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            ClearInputs();
        }
        
        
        private void ClearInputs()
        {
            CityInput.Clear();
            CountryInput.Clear();
            DurationInput.Clear();
            TypeComboBox.SelectedIndex = -1; // Clear selection
            GuestsInput.Clear();
            
        }
        
        private void ViewAll_Click(object sender, RoutedEventArgs e)
        {
            // Clear search inputs
            ClearInputs();
            // Show all tours
            ResultsListView.ItemsSource = _repo.GetAll();

            // If no tours found, show a message
            if (_repo.GetAll().Count == 0)
            {
                MessageBox.Show("No tours available.", "Search Results", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
       public void MakeReservation(object sender, RoutedEventArgs e)
        {
            if (LoggedInUser == null || LoggedInUser.Role != User.UserRole.Tourist)
            {
                MessageBox.Show("You must be logged in as a tourist to book a tour.", "Booking Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var button = sender as Button;
            var selectedTour = button?.Tag as Tour;
            var reservationService = new ReservationService();

            if (selectedTour != null)
            {
                NavigationService?.Navigate(new BookTour(selectedTour, LoggedInUser, reservationService));
            }
            else
            {
                MessageBox.Show("Could not determine selected tour.", "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        

    }

  
 
    
}