using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Presentation.ViewModel;
using BookingApp.Services;


namespace BookingApp.Presentation.View
{
    public partial class SearchAccommodationPage : Page
    {
        private AccommodationRepository _accommodationRepo;
        private AccommodationService _accommodationService;

        public User LoggedInUser { get; set; }
        private ReservationRepository _reservationRepo;

        public SearchAccommodationPage(User guest, AccommodationService accommodationService)
        {
            InitializeComponent();
            LoggedInUser = guest;
            _accommodationService = accommodationService;
           // _reservationRepo = new ReservationRepository();
           // _accommodationRepo = new AccommodationRepository();
            DataContext = new SearchAccommodationViewModel(LoggedInUser, accommodationService, new ReservationService());
        }


/*
        private void SearchClick(object sender, RoutedEventArgs e)
        {
            // Get input values
            string name = NameInput.Text;
            string country = CountryInput.Text;
            string city = CityInput.Text;
            Accommodation.AccommodationType? type = null;

            if (TypeComboBox.SelectedItem is ComboBoxItem item &&
                Enum.TryParse(item.Content.ToString(), out Accommodation.AccommodationType parsedType))
            {
                type = parsedType;
            }


            int? guests = int.TryParse(GuestsInput.Text, out var g) ? g : null;
            int? days = int.TryParse(DaysInput.Text, out var d) ? d : null;

            // Perform search
            var results = _accommodationService.SearchAccommodation(name, country, city, type, guests, days);

            // Bind results to list
            ResultsListView.ItemsSource = results;

            // If no results found, show a message
            if (results.Count == 0)
            {
                MessageBox.Show("No accommodations found matching your criteria.", "Search Results", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            ClearInputs();
        }

        private void ClearInputs()
        {
            NameInput.Clear();
            CountryInput.Clear();
            CityInput.Clear();
            TypeComboBox.SelectedIndex = -1; // Clear selection
            GuestsInput.Clear();
            DaysInput.Clear();
        }

        private void ViewAllClick(object sender, RoutedEventArgs e)
        {
            // Clear search inputs
            ClearInputs();
            // Show all accommodations
            ResultsListView.ItemsSource = _accommodationService.GetAll();

            // If no accommodations found, show a message
            if (_accommodationService.GetAll().Count == 0)
            {
                MessageBox.Show("No accommodations available.", "Search Results", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void BookClick(object sender, RoutedEventArgs e)
        {
            if (LoggedInUser == null || LoggedInUser.Role != User.UserRole.Guest)
            {
                MessageBox.Show("You must be logged in as a guest to book an accommodation.", "Booking Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var button = sender as Button;
            var selectedAccommodation = button?.Tag as Accommodation;
            var reservationService = new ReservationService();

            if (selectedAccommodation != null)
            {
                NavigationService?.Navigate(new BookingPage(selectedAccommodation, LoggedInUser, reservationService));
            }
            else
            {
                MessageBox.Show("Could not determine selected accommodation.", "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }   */
    }
}
