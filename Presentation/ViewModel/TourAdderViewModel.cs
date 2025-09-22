using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using MessageBox = System.Windows.MessageBox;

namespace BookingApp.ViewModels
{
    public class TourAdderViewModel : ViewModelBase, INotifyPropertyChanged
    {
        private readonly TourService _tourService;
        private readonly TourTrackingService _tourTrackingService;
        private readonly TourRequestService _tourRequestService;

        public ObservableCollection<DateTime> StartDates { get; set; } = new ObservableCollection<DateTime>();
        public ObservableCollection<string> ImagePaths { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> KeyPoints { get; set; } = new ObservableCollection<string>();

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private string _location;
        public string Location
        {
            get => _location;
            set { _location = value; OnPropertyChanged(nameof(Location)); }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        private Language _language;
        public Language Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(nameof(Language)); }
        }

        public Array Languages => Enum.GetValues(typeof(Language));

        private int _maxTourists;
        public int MaxTourists
        {
            get => _maxTourists;
            set { _maxTourists = value; OnPropertyChanged(nameof(MaxTourists)); }
        }

        private double _durationInHours;
        public double DurationInHours
        {
            get => _durationInHours;
            set { _durationInHours = value; OnPropertyChanged(nameof(DurationInHours)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TourAdderViewModel()
        {
            _tourService = new TourService();
            _tourTrackingService = new TourTrackingService();
            _tourRequestService = new TourRequestService();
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
            catch (Exception ex)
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
            catch (Exception ex)
            {
                MessageBox.Show("No language suggestions available based on recent requests.", 
                    "No Suggestions", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void AddKeyPoint(string keyPoint)
        {
            if (!keyPoint.Any(char.IsDigit) && keyPoint.Any())
            {
                KeyPoints.Add(keyPoint);
            }
            else
            {
                MessageBox.Show("You can use only letters", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void RemoveKeyPoint(string keyPoint)
        {
            KeyPoints.Remove(keyPoint);
        }

        public void AddStartDate(DateTime date, TimeSpan time)
        {
            var combinedDateTime = date + time;
            if (combinedDateTime < DateTime.Now)
            {
                MessageBox.Show("Start date cannot be before today.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            StartDates.Add(combinedDateTime);
        }

        public void RemoveStartDate(DateTime date)
        {
            StartDates.Remove(date);
        }

        public void AddImagePath()
        {
            OpenFileDialog saveFileDialog = new OpenFileDialog
            {
                Filter = "png files (*.png)|*.png|jpg files (*.jpg)|*.jpg",
                Title = "Choose picture",
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)  
            {
                ImagePaths.Add(saveFileDialog.FileName);
            }
        }

        public void RemoveImagePath(string imagePath)
        {
            ImagePaths.Remove(imagePath);
        }

        public bool SaveTour()
        {
            if (!AreInputsValid())
                return false;

            var location = CreateLocationFromInput();
            if (location == null)
            {
                MessageBox.Show("Invalid location format. Please use 'City, Country' format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!TryCreateTourFromInput(location, out Tour tour))
            {
                MessageBox.Show("Invalid language selection.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            SaveTourAndTrackings(tour);
            return true;
        }

        private bool AreInputsValid()
        {
            return AreTextFieldsFilled() && AreNumericFieldsValid() &&
                   AreNameAndDescriptionValid() && AreKeyPointsValid() &&
                   AreDatesValid() && AreImagePathsValid();
        }

        private bool AreTextFieldsFilled()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Location) ||
                string.IsNullOrWhiteSpace(Description) ||
                string.IsNullOrWhiteSpace(MaxTourists.ToString()) ||
                string.IsNullOrWhiteSpace(DurationInHours.ToString()) ||
                Language == null)
            {
                MessageBox.Show("Please fill in all the fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private bool AreNumericFieldsValid()
        {
            bool isValid = int.TryParse(MaxTourists.ToString(), out int maxTourists) &&
                            double.TryParse(DurationInHours.ToString(), out double duration) &&
                            maxTourists > 0 && duration > 0;

            if (!isValid)
            {
                MessageBox.Show("Numeric fields contain invalid characters or are not positive numbers.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return isValid;
        }

        private bool AreNameAndDescriptionValid()
        {
            if (IsConsistingOfNumbersOnly(Name) || IsConsistingOfNumbersOnly(Description))
            {
                MessageBox.Show("Name and Description cannot consist of numbers only.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private bool AreKeyPointsValid()
        {
            if (KeyPoints.Count < 2)
            {
                MessageBox.Show("At least two key points are required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private bool AreDatesValid()
        {
            if (StartDates.Any(date => date < DateTime.Now))
            {
                MessageBox.Show("Start dates cannot be in the past.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private bool IsConsistingOfNumbersOnly(string input)
        {
            return input.All(char.IsDigit);
        }

        private bool AreImagePathsValid()
        {
            if (ImagePaths.Count < 1)
            {
                MessageBox.Show("At least one image is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private Location CreateLocationFromInput()
        {
            var locationParts = Location.Split(',');
            if (locationParts.Length != 2)
            {
                return null;
            }
            return new Location(locationParts[0].Trim(), locationParts[1].Trim());
        }

        private bool TryCreateTourFromInput(Location location, out Tour tour)
        {
            tour = new Tour(
                Name,
                location,
                Description,
                Language,
                MaxTourists,
                KeyPoints.ToList(),
                StartDates.ToList(),
                DurationInHours,
                ImagePaths.ToList());

            return true;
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
    }
}