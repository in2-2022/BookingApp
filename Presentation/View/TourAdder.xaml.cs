using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.View.GuideView;
using BookingApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.GuideView
{
    public partial class TourAdder : Page
    {
        private readonly TourAdderViewModel _viewModel;

        public TourAdder()
        {
            InitializeComponent();
            _viewModel = new TourAdderViewModel();
            this.DataContext = _viewModel;
            
            // Load suggestions when page loads
            LoadSuggestions();
        }

        private void LoadSuggestions()
        {
            var (location, language) = _viewModel.GetMostWantedSuggestions();
            
            if (!string.IsNullOrEmpty(location))
            {
                SuggestedLocationButton.Content = $"Get Most Wanted Location";
                SuggestedLocationButton.Visibility = Visibility.Visible;
            }
            else
            {
                SuggestedLocationButton.Visibility = Visibility.Collapsed;
            }
            
            if (!string.IsNullOrEmpty(language))
            {
                SuggestedLanguageButton.Content = $"Get Most Wanted Language";
                SuggestedLanguageButton.Visibility = Visibility.Visible;
            }
            else
            {
                SuggestedLanguageButton.Visibility = Visibility.Collapsed;
            }
        }

        private void SelectMostWantedLocation(object sender, RoutedEventArgs e)
        {
            _viewModel.ApplyMostWantedLocationSuggestion();
        }

        private void SelectMostWantedLanguage(object sender, RoutedEventArgs e)
        {
            _viewModel.ApplyMostWantedLanguageSuggestion();
        }
        
        private void AddKeyPoint(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(keyPointTextBox.Text))
            {
                _viewModel.AddKeyPoint(keyPointTextBox.Text);
                keyPointTextBox.Clear();
            }
        }

        private void RemoveKeyPoint(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is string keyPoint)
            {
                _viewModel.RemoveKeyPoint(keyPoint);
            }
        }

        private void AddStartDate(object sender, RoutedEventArgs e)
        {
            if (!startDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TimeSpan.TryParse(startTimePicker.Text, out TimeSpan time))
            {
                MessageBox.Show("Please enter a valid time in HH:MM format.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _viewModel.AddStartDate(startDatePicker.SelectedDate.Value, time);
            startTimePicker.Clear();
        }

        private void RemoveStartDate(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is DateTime date)
            {
                _viewModel.RemoveStartDate(date);
            }
        }

        private void AddImagePath(object sender, RoutedEventArgs e)
        {
            _viewModel.AddImagePath();
            imagePathTextBox.Clear();
        }

        private void RemoveImagePath(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is string path)
            {
                _viewModel.RemoveImagePath(path);
            }
        }

        private void AddTour(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SaveTour())
            {
                MessageBox.Show("Tour added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}