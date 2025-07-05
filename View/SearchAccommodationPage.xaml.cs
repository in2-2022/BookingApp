using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace BookingApp.View
{
    public partial class SearchAccommodationPage : Page
    {
        private AccommodationRepository _repo;

        public User LoggedInUser { get; set; }

        public SearchAccommodationPage()
        {
            InitializeComponent();
            _repo = new AccommodationRepository();
        }



        private void Search_Click(object sender, RoutedEventArgs e)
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
            var results = _repo.SearchAccommodation(name, country, city, type, guests, days);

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

        private void ViewAll_Click(object sender, RoutedEventArgs e)
        {
            // Clear search inputs
            ClearInputs();
            // Show all accommodations
            ResultsListView.ItemsSource = _repo.GetAll();

            // If no accommodations found, show a message
            if (_repo.GetAll().Count == 0)
            {
                MessageBox.Show("No accommodations available.", "Search Results", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
