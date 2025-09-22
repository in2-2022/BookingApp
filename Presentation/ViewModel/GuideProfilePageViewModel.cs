using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class ActiveTourViewModel
    {
        public int TrackingId { get; set; }
        public string TourName { get; set; }
        public string Location { get; set; }
        public string StartTime { get; set; }
        public int VisitorCount { get; set; }
        public string CurrentCheckpoint { get; set; }
    }

    public class GuideProfilePageViewModel : ViewModelBase
    {
        private readonly TourTrackingService _trackingService;
        private readonly TourService _tourService;
        private readonly UserService _userService;
        private readonly User _currentUser;

        private string _username = "";
        private string _avatarInitials = "";
        private int _userId = 0;
        private ObservableCollection<ActiveTourViewModel> _activeTours = new ObservableCollection<ActiveTourViewModel>();

        // Navigation callbacks
        public Action NavigateToLiveTour { get; set; }
        public Action<ActiveTourViewModel> NavigateToManageTour { get; set; }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string AvatarInitials
        {
            get => _avatarInitials;
            set => SetProperty(ref _avatarInitials, value);
        }

        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        public ObservableCollection<ActiveTourViewModel> ActiveTours
        {
            get => _activeTours;
            set => SetProperty(ref _activeTours, value);
        }

        public string ActiveToursHeader => ActiveTours.Count > 0
            ? $"Active Tours ({ActiveTours.Count})"
            : "Active Tours";

        public Visibility HasActiveToursVisibility => ActiveTours.Count > 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        public Visibility NoActiveToursVisibility => ActiveTours.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        public ICommand LogoutCommand { get; }
        public ICommand TutorialsCommand { get; }
        public ICommand ManageTourCommand { get; }
        public ICommand EndTourCommand { get; }
        public ICommand StartNewTourCommand { get; }
        public ICommand RefreshCommand { get; }

        public GuideProfilePageViewModel(User currentUser)
        {
            _trackingService = new TourTrackingService();
            _tourService = new TourService();
            _userService = new UserService();
            _currentUser = currentUser;

            LogoutCommand = new RelayCommand(_ => Logout());
            TutorialsCommand = new RelayCommand(_ => OpenTutorials());
            ManageTourCommand = new RelayCommand(ManageTour);
            EndTourCommand = new RelayCommand(EndTour);
            StartNewTourCommand = new RelayCommand(_ => StartNewTour());
            RefreshCommand = new RelayCommand(_ => LoadActiveTours());

            LoadUserProfile();
            LoadActiveTours();
        }

        private void LoadUserProfile()
        {
            if (_currentUser != null)
            {
                Username = _currentUser.Username;
                UserId = _currentUser.Id;
                AvatarInitials = GenerateInitials(_currentUser.Username);
            }
        }

        private string GenerateInitials(string username)
        {
            if (string.IsNullOrEmpty(username)) return "?";

            var parts = username.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            }
            else if (parts.Length == 1 && parts[0].Length >= 2)
            {
                return $"{parts[0][0]}{parts[0][1]}".ToUpper();
            }
            else
            {
                return username.Substring(0, Math.Min(2, username.Length)).ToUpper();
            }
        }

        private void LoadActiveTours()
        {
            try
            {
                var activeTrackings = _trackingService.GetAllActive();
                var tourViewModels = new List<ActiveTourViewModel>();

                foreach (var tracking in activeTrackings)
                {
                    var tour = _tourService.GetById(tracking.TourId);
                    if (tour != null)
                    {
                        tourViewModels.Add(new ActiveTourViewModel
                        {
                            TrackingId = tracking.Id,
                            TourName = tour.Name,
                            Location = tour.Location?.FullLocation ?? "Unknown Location",
                            StartTime = tracking.StartDateTime.ToString("HH:mm"),
                            VisitorCount = tracking.StartVisitorsIds?.Count ?? 0,
                            CurrentCheckpoint = tracking.CurrentKeyPointName ?? "Starting Point"
                        });
                    }
                }

                ActiveTours.Clear();
                foreach (var tour in tourViewModels)
                {
                    ActiveTours.Add(tour);
                }

                // Notify UI about visibility changes
                OnPropertyChanged(nameof(ActiveToursHeader));
                OnPropertyChanged(nameof(HasActiveToursVisibility));
                OnPropertyChanged(nameof(NoActiveToursVisibility));
            }
            catch (Exception)
            {
                ActiveTours.Clear();
                OnPropertyChanged(nameof(ActiveToursHeader));
                OnPropertyChanged(nameof(HasActiveToursVisibility));
                OnPropertyChanged(nameof(NoActiveToursVisibility));
            }
        }

        private void OpenTutorials()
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

        private void ManageTour(object parameter)
        {
            if (parameter is ActiveTourViewModel tourViewModel)
            {
                if (NavigateToManageTour != null)
                {
                    NavigateToManageTour(tourViewModel);
                }
                else
                {
                    MessageBox.Show($"Navigate to manage tour: {tourViewModel.TourName}",
                        "Manage Tour", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void EndTour(object parameter)
        {
            if (parameter is ActiveTourViewModel tourViewModel)
            {
                var result = MessageBox.Show($"Are you sure you want to end the tour '{tourViewModel.TourName}'?",
                    "End Tour", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var endedTour = _trackingService.EndTour(tourViewModel.TrackingId);

                        if (endedTour != null)
                        {
                            MessageBox.Show("Tour ended successfully!",
                                "Tour Ended", MessageBoxButton.OK, MessageBoxImage.Information);

                            LoadActiveTours();
                        }
                        else
                        {
                            MessageBox.Show("Could not end the tour. Please try again.",
                                "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error ending tour: {ex.Message}",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void StartNewTour()
        {
            if (NavigateToLiveTour != null)
            {
                NavigateToLiveTour();
            }
            else
            {
                MessageBox.Show("Navigate to Live Tour Management page would be implemented here.",
                    "Start New Tour", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Pronađi trenutni prozor i zatvori ga
                    var currentWindow = Application.Current.Windows
                        .OfType<Window>()
                        .SingleOrDefault(w => w.DataContext == this);

                    currentWindow?.Close();

                    // Nakon zatvaranja otvori login formu
                    var signInForm = new BookingApp.Presentation.View.SignInForm();
                    signInForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error while logging out: {ex.Message}",
                        "Logout Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
