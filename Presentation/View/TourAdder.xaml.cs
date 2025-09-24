using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.View.GuideView;
using BookingApp.ViewModels;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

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
            
            _viewModel.ErrorsChanged += ViewModel_ErrorsChanged;
            _viewModel.ImageAdded += ViewModel_ImageAdded;
            
            UpdateErrorDisplays();
        }

        private void ViewModel_ErrorsChanged(object sender, DataErrorsChangedEventArgs e)
        {
            UpdateErrorDisplays();
        }

        private void ViewModel_ImageAdded(object sender, string imagePath)
        {
            // Update the readonly textbox to show the last added image path
            imagePathTextBox.Text = Path.GetFileName(imagePath);
        }

        private void UpdateErrorDisplays()
        {
            UpdateFieldError(NameErrors, "Name");
            UpdateFieldError(LocationErrors, "Location");
            UpdateFieldError(DescriptionErrors, "Description");
            UpdateFieldError(LanguageErrors, "Language");
            UpdateFieldError(MaxTouristsErrors, "MaxTourists");
            UpdateFieldError(DurationErrors, "DurationInHours");

            UpdateCollectionError(KeyPointsErrorBorder, KeyPointsErrors, "KeyPoints");
            UpdateCollectionError(StartDatesErrorBorder, StartDatesErrors, "StartDates");
            UpdateCollectionError(ImagePathsErrorBorder, ImagePathsErrors, "ImagePaths");

            SaveButton.IsEnabled = _viewModel.CanSave();
        }

        private void UpdateFieldError(TextBlock errorTextBlock, string propertyName)
        {
            var errors = _viewModel.GetErrors(propertyName).Cast<string>().ToArray();
            if (errors.Any())
            {
                errorTextBlock.Text = string.Join(Environment.NewLine, errors);
                errorTextBlock.Visibility = Visibility.Visible;
            }
            else
            {
                errorTextBlock.Text = string.Empty;
                errorTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateCollectionError(Border errorBorder, TextBlock errorTextBlock, string propertyName)
        {
            var errors = _viewModel.GetErrors(propertyName).Cast<string>().ToArray();
            if (errors.Any())
            {
                errorTextBlock.Text = string.Join(Environment.NewLine, errors);
                errorBorder.Visibility = Visibility.Visible;
            }
            else
            {
                errorTextBlock.Text = string.Empty;
                errorBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void SuggestLocation(object sender, RoutedEventArgs e)
        {
            _viewModel.SuggestMostRequestedLocation();
        }

        private void SuggestLanguage(object sender, RoutedEventArgs e)
        {
            _viewModel.SuggestMostRequestedLanguage();
        }
        
        private void AddKeyPoint(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(keyPointTextBox.Text))
            {
                if (_viewModel.AddKeyPoint(keyPointTextBox.Text))
                {
                    keyPointTextBox.Clear();
                }
            }
            else
            {
                MessageBox.Show("Please enter a key point.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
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

            if (_viewModel.AddStartDate(startDatePicker.SelectedDate.Value, time))
            {
                startTimePicker.Clear();
                startDatePicker.SelectedDate = null;
            }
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
        }

        private void RemoveImagePath(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is string path)
            {
                _viewModel.RemoveImagePath(path);
            }
        }

        private void OpenTutorials(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://youtube.com/playlist?list=PL0Oq4BTV501mAYskOnWsx9zDx84lyrrcH&si=RuDtkXF6OgsRp051",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open tutorials: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddTour(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SaveTour())
            {
                // Clear form after successful save
                _viewModel.ClearForm();
                keyPointTextBox.Clear();
                startTimePicker.Clear();
                startDatePicker.SelectedDate = null;
                imagePathTextBox.Clear();
            }
        }
    }
}