using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using MessageBox = System.Windows.MessageBox;

namespace BookingApp.ViewModels
{
    public class TourAdderViewModel : ViewModelBase
    {
        private readonly TourService _tourService;
        private readonly TourTrackingService _tourTrackingService;
        private readonly TourRequestService _tourRequestService;

        public event EventHandler<string> ImageAdded;

        public ObservableCollection<DateTime> StartDates { get; set; } = new ObservableCollection<DateTime>();
        public ObservableCollection<string> ImagePaths { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> KeyPoints { get; set; } = new ObservableCollection<string>();

        private string _name = string.Empty;
        private string _location = string.Empty;
        private string _description = string.Empty;
        private Language _language;
        private string _maxTourists = string.Empty;
        private string _durationInHours = string.Empty;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public Language Language
        {
            get => _language;
            set => SetProperty(ref _language, value);
        }

        public Array Languages => Enum.GetValues(typeof(Language));

        public string MaxTourists
        {
            get => _maxTourists;
            set => SetProperty(ref _maxTourists, value);
        }

        public string DurationInHours
        {
            get => _durationInHours;
            set => SetProperty(ref _durationInHours, value);
        }

        public int MaxTouristsValue => int.TryParse(MaxTourists, out int value) ? value : 0;
        public double DurationInHoursValue => double.TryParse(DurationInHours, out double value) ? value : 0;

        public TourAdderViewModel()
        {
            _tourService = new TourService();
            _tourTrackingService = new TourTrackingService();
            _tourRequestService = new TourRequestService();
            
            StartDates.CollectionChanged += (s, e) => ValidateCollections();
            ImagePaths.CollectionChanged += (s, e) => ValidateCollections();
            KeyPoints.CollectionChanged += (s, e) => ValidateCollections();
        }

        protected override void ValidateProperty(object value, string propertyName)
        {
            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(Name):
                    ValidateName(value as string, errors);
                    break;
                case nameof(Location):
                    ValidateLocation(value as string, errors);
                    break;
                case nameof(Description):
                    ValidateDescription(value as string, errors);
                    break;
                case nameof(Language):
                    ValidateLanguage(value, errors);
                    break;
                case nameof(MaxTourists):
                    ValidateMaxTourists(value as string, errors);
                    break;
                case nameof(DurationInHours):
                    ValidateDurationInHours(value as string, errors);
                    break;
            }

            SetErrors(propertyName, errors);
        }

        private void ValidateName(string name, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Tour name is required.");
            }
            else if (name.Length < 3)
            {
                errors.Add("Tour name must be at least 3 characters long.");
            }
            else if (name.Length > 100)
            {
                errors.Add("Tour name cannot exceed 100 characters.");
            }
            else if (IsConsistingOfNumbersOnly(name))
            {
                errors.Add("Tour name cannot consist of numbers only.");
            }
            else if (!Regex.IsMatch(name, @"^[a-zA-Z0-9\s\-_.,!?]+$"))
            {
                errors.Add("Tour name contains invalid characters.");
            }
        }

        private void ValidateLocation(string location, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                errors.Add("Location is required.");
            }
            else if (location.Length < 3)
            {
                errors.Add("Location must be at least 3 characters long.");
            }
            else if (location.Length > 200)
            {
                errors.Add("Location cannot exceed 200 characters.");
            }
            else
            {
                var locationParts = location.Split(',');
                if (locationParts.Length != 2)
                {
                    errors.Add("Location must be in 'City, Country' format.");
                }
                else
                {
                    var city = locationParts[0].Trim();
                    var country = locationParts[1].Trim();
                    
                    if (string.IsNullOrWhiteSpace(city))
                    {
                        errors.Add("City name cannot be empty.");
                    }
                    else if (city.Length < 2)
                    {
                        errors.Add("City name must be at least 2 characters long.");
                    }
                    
                    if (string.IsNullOrWhiteSpace(country))
                    {
                        errors.Add("Country name cannot be empty.");
                    }
                    else if (country.Length < 2)
                    {
                        errors.Add("Country name must be at least 2 characters long.");
                    }
                    
                    if (!Regex.IsMatch(city, @"^[a-zA-Z\s\-']+$"))
                    {
                        errors.Add("City name contains invalid characters.");
                    }
                    
                    if (!Regex.IsMatch(country, @"^[a-zA-Z\s\-']+$"))
                    {
                        errors.Add("Country name contains invalid characters.");
                    }
                }
            }
        }

        private void ValidateDescription(string description, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                errors.Add("Description is required.");
            }
            else if (description.Length < 10)
            {
                errors.Add("Description must be at least 10 characters long.");
            }
            else if (description.Length > 1000)
            {
                errors.Add("Description cannot exceed 1000 characters.");
            }
            else if (IsConsistingOfNumbersOnly(description))
            {
                errors.Add("Description cannot consist of numbers only.");
            }
        }

        private void ValidateLanguage(object language, List<string> errors)
        {
            if (language == null || !Enum.IsDefined(typeof(Language), language))
            {
                errors.Add("Please select a valid language.");
            }
        }

        private void ValidateMaxTourists(string maxTourists, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(maxTourists))
            {
                errors.Add("Maximum tourists is required.");
            }
            else if (!int.TryParse(maxTourists, out int value))
            {
                errors.Add("Maximum tourists must be a valid number.");
            }
            else if (value <= 0)
            {
                errors.Add("Maximum tourists must be greater than 0.");
            }
            else if (value > 50)
            {
                errors.Add("Maximum tourists cannot exceed 50.");
            }
        }

        private void ValidateDurationInHours(string duration, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(duration))
            {
                errors.Add("Duration is required.");
            }
            else if (!double.TryParse(duration, out double value))
            {
                errors.Add("Duration must be a valid number.");
            }
            else if (value <= 0)
            {
                errors.Add("Duration must be greater than 0 hours.");
            }
            else if (value > 24)
            {
                errors.Add("Duration cannot exceed 24 hours.");
            }
            else if (value % 0.5 != 0)
            {
                errors.Add("Duration must be in 30-minute increments (e.g., 1, 1.5, 2, 2.5).");
            }
        }

        private void ValidateCollections()
        {
            var errors = new List<string>();

            if (KeyPoints.Count < 2)
            {
                errors.Add("At least 2 key points are required.");
            }
            SetErrors("KeyPoints", KeyPoints.Count < 2 ? new[] { "At least 2 key points are required." } : null);

            if (StartDates.Count == 0)
            {
                errors.Add("At least one start date is required.");
            }
            else if (StartDates.Any(date => date < DateTime.Now))
            {
                errors.Add("Start dates cannot be in the past.");
            }
            SetErrors("StartDates", StartDates.Count == 0 ? new[] { "At least one start date is required." } : 
                     StartDates.Any(d => d < DateTime.Now) ? new[] { "Start dates cannot be in the past." } : null);

            if (ImagePaths.Count == 0)
            {
                errors.Add("At least one image is required.");
            }
            SetErrors("ImagePaths", ImagePaths.Count == 0 ? new[] { "At least one image is required." } : null);

            OnPropertyChanged(nameof(HasErrors));
        }

        private bool IsConsistingOfNumbersOnly(string input)
        {
            return !string.IsNullOrEmpty(input) && input.All(char.IsDigit);
        }

        private bool IsValidStartTime(TimeSpan time)
        {
            var allowedMinutes = new[] { 0, 15, 30, 45 };
            return allowedMinutes.Contains(time.Minutes) && time.Seconds == 0 && time.Milliseconds == 0;
        }

        public bool CanSave()
        {
            return !HasErrors &&
                   !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Location) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   Language != default(Language) &&
                   !string.IsNullOrWhiteSpace(MaxTourists) &&
                   !string.IsNullOrWhiteSpace(DurationInHours) &&
                   KeyPoints.Count >= 2 &&
                   StartDates.Count > 0 &&
                   ImagePaths.Count > 0;
        }

        public void SuggestMostRequestedLocation()
        {
            try
            {
                string mostRequestedLocation = _tourRequestService.GetMostWantedLocation();
                Location = mostRequestedLocation;
                MessageBox.Show($"Location set to: {mostRequestedLocation}", "Suggestion Applied", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("No location suggestions available based on recent requests.", 
                    "No Suggestions", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void SuggestMostRequestedLanguage()
        {
            try
            {
                int mostRequestedLanguageId = _tourRequestService.GetMostWantedLanguage();
                Language = (Language)mostRequestedLanguageId;
                MessageBox.Show($"Language set to: {Language}", "Suggestion Applied", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("No language suggestions available based on recent requests.", 
                    "No Suggestions", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public bool AddKeyPoint(string keyPoint)
        {
            if (string.IsNullOrWhiteSpace(keyPoint))
            {
                MessageBox.Show("Key point cannot be empty.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (keyPoint.Length < 3)
            {
                MessageBox.Show("Key point must be at least 3 characters long.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (keyPoint.Length > 200)
            {
                MessageBox.Show("Key point cannot exceed 200 characters.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (keyPoint.Any(char.IsDigit) && keyPoint.All(c => char.IsDigit(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("Key point cannot consist only of numbers and spaces.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (KeyPoints.Any(kp => kp.Equals(keyPoint, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("This key point already exists.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            KeyPoints.Add(keyPoint.Trim());
            return true;
        }

        public void RemoveKeyPoint(string keyPoint)
        {
            KeyPoints.Remove(keyPoint);
        }

        public bool AddStartDate(DateTime date, TimeSpan time)
        {
            if (!IsValidStartTime(time))
            {
                MessageBox.Show("Start time minutes must be exactly 00, 15, 30, or 45.", "Invalid Time", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var combinedDateTime = date + time;
            
            if (combinedDateTime < DateTime.Now)
            {
                MessageBox.Show("Start date cannot be in the past.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StartDates.Any(d => Math.Abs((d - combinedDateTime).TotalMinutes) < 1))
            {
                MessageBox.Show("This date and time already exists.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            StartDates.Add(combinedDateTime);
            return true;
        }

        public void RemoveStartDate(DateTime date)
        {
            StartDates.Remove(date);
        }

        public void AddImagePath()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                Title = "Choose picture",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)  
            {
                var filePath = openFileDialog.FileName;
                
                if (ImagePaths.Contains(filePath))
                {
                    MessageBox.Show("This image is already added.", "Duplicate Image", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (!IsValidImageFile(filePath))
                {
                    MessageBox.Show("The selected file is not a valid image or cannot be loaded.", "Invalid Image", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ImagePaths.Add(filePath);
                
                ImageAdded?.Invoke(this, filePath);
            }
        }

        private bool IsValidImageFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return false;

                var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                
                return bitmap.PixelWidth > 0 && bitmap.PixelHeight > 0;
            }
            catch
            {
                return false;
            }
        }

        public void RemoveImagePath(string imagePath)
        {
            ImagePaths.Remove(imagePath);
        }

        public bool SaveTour()
        {
            ValidateAllProperties();
            ValidateCollections();

            if (!CanSave())
            {
                var allErrors = string.Join("\n• ", AllErrors);
                MessageBox.Show($"Please fix the following errors before saving:\n• {allErrors}", 
                    "Validation Errors", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                var location = CreateLocationFromInput();
                var tour = CreateTourFromInput(location);
                SaveTourAndTrackings(tour);
                
                MessageBox.Show("Tour saved successfully!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving tour: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private Location CreateLocationFromInput()
        {
            var locationParts = Location.Split(',');
            return new Location(locationParts[0].Trim(), locationParts[1].Trim());
        }

        private Tour CreateTourFromInput(Location location)
        {
            return new Tour(
                Name.Trim(),
                location,
                Description.Trim(),
                Language,
                MaxTouristsValue,
                KeyPoints.ToList(),
                StartDates.ToList(),
                DurationInHoursValue,
                ImagePaths.ToList());
        }

        private void SaveTourAndTrackings(Tour tour)
        {
            _tourService.AddTour(tour);
            AddTourTrackings(tour, StartDates.ToList());
        }

        private void AddTourTrackings(Tour tour, List<DateTime> startDateTimes)
        {
            foreach (DateTime date in startDateTimes)
            {
                int tourId = _tourService.GetByName(tour.Name).Id;
                var keyPoints = tour.KeyPoints.Select(kp => new KeyPoint(kp)).ToList();
                var tourTracking = new TourTracking(tourId, tour.MaxNumberOfTourists, false, keyPoints, tour.KeyPoints.First(), date);
                _tourTrackingService.Save(tourTracking);
            }
        }

        public void ClearForm()
        {
            Name = string.Empty;
            Location = string.Empty;
            Description = string.Empty;
            Language = default(Language);
            MaxTourists = string.Empty;
            DurationInHours = string.Empty;
            KeyPoints.Clear();
            StartDates.Clear();
            ImagePaths.Clear();
            ClearErrors();
        }
    }
}