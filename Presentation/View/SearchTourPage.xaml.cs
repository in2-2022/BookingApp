using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;


namespace BookingApp.Presentation.View
{
    public partial class SearchTourPage : Page
    {
        public User LoggedInUser { get; set; }
        
        private TourRepository _repo;
        private readonly TourService _tourService;
        
        private List<Tour> _currentTours;


        

        public SearchTourPage()
        {
            InitializeComponent();
            _repo = new TourRepository();
            
            _tourService = new TourService();
            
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
       
       private void ReserveButton_Click(object sender, RoutedEventArgs e)
       {
           if (ResultsListView.SelectedItem is Tour selectedTour)
           {
               var bookingPage = new TourBooking(selectedTour)
               {
                   LoggedInUser = this.LoggedInUser
               };
               this.NavigationService.Navigate(bookingPage);
           }
           else
           {
               MessageBox.Show("Izaberite turu pre rezervacije.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
           }
       }
       
       private void BackButton_Click(object sender, RoutedEventArgs e)
       {
           if (this.NavigationService.CanGoBack)
               this.NavigationService.GoBack();
       }
        

    }

  
 
    
}