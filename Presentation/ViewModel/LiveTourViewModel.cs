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
    public class LiveTourViewModel : ViewModelBase
    {
        private readonly TourTrackingService _trackingService;
        private readonly TourService _tourService;
        private readonly VisitorService _touristService;

        private TourTracking _activeTracking;
        private string _activeTourTitle = "No Active Tour";
        private string _currentCheckpoint = "";

        public ObservableCollection<TourTrackingViewModel> Tours { get; set; }
        public ObservableCollection<KeyPointDTO> KeyPoints { get; set; }
        public ObservableCollection<Visitor> AvailableVisitors { get; set; }

        public string ActiveTourTitle
        {
            get => _activeTourTitle;
            set => SetProperty(ref _activeTourTitle, value);
        }

        public string CurrentCheckpoint
        {
            get => _currentCheckpoint;
            set => SetProperty(ref _currentCheckpoint, value);
        }

        public bool CanStartTour => _activeTracking == null;
        public bool CanMarkNextCheckpoint => _activeTracking != null && !_trackingService.IsTourFinished(_activeTracking);
        public bool CanCompleteTour => _activeTracking != null;
        public Visibility IsActiveTourVisible => _activeTracking != null ? Visibility.Visible : Visibility.Collapsed;
        public Visibility NoActiveTourVisible => _activeTracking == null ? Visibility.Visible : Visibility.Collapsed;

        public ICommand StartTourCommand { get; }
        public ICommand MarkNextCheckpointCommand { get; }
        public ICommand AddVisitorCommand { get; }
        public ICommand CompleteTourCommand { get; }
        public ICommand EndTourEarlyCommand { get; }

        public LiveTourViewModel()
        {
            _trackingService = new TourTrackingService();
            _tourService = new TourService();
            _touristService = new VisitorService();

            Tours = new ObservableCollection<TourTrackingViewModel>();
            KeyPoints = new ObservableCollection<KeyPointDTO>();
            AvailableVisitors = new ObservableCollection<Visitor>();

            StartTourCommand = new RelayCommand(StartTour, _ => CanStartTour);
            MarkNextCheckpointCommand = new RelayCommand(_ => MarkNextCheckpoint(), _ => CanMarkNextCheckpoint);
            AddVisitorCommand = new RelayCommand(AddVisitor);
            CompleteTourCommand = new RelayCommand(_ => CompleteTour(), _ => CanCompleteTour);
            EndTourEarlyCommand = new RelayCommand(_ => EndTourEarly(), _ => CanCompleteTour);

            LoadTodaysTours();
            CheckForActiveTour();
        }

        private void LoadTodaysTours()
        {
            Tours.Clear();

            var todaysTrackings = _trackingService.GetByDate(DateTime.Now);

            foreach (var tracking in todaysTrackings.Where(t =>
                         t.StartDateTime.Date == DateTime.Now.Date &&
                         t.StartVisitorsIds.Count > 0))
            {
                var endedTracking = _trackingService.GetEndedById(tracking.Id);
                if (endedTracking != null) continue;
                var tour = _tourService.GetById(tracking.TourId);
                if (tour != null)
                {
                    var viewModel = new TourTrackingViewModel(
                        tracking.Id,
                        tour.Name,
                        tracking.StartDateTime,
                        tracking.StartVisitorsIds.Count
                    );
                    viewModel.Tour = tour;
                    viewModel.Tracking = tracking;
                    viewModel.Location = tour.Location.FullLocation;

                    Tours.Add(viewModel);
                }
            }
        }

        private void CheckForActiveTour()
        {
            var activeTrackings = _trackingService.GetAllActive();

            if (activeTrackings.Count > 0)
            {
                _activeTracking = activeTrackings.First();
                var tour = _tourService.GetById(_activeTracking.TourId);

                if (tour != null)
                {
                    ActiveTourTitle = $"Active: {tour.Name}";
                    CurrentCheckpoint = _activeTracking.CurrentKeyPointName;

                    LoadKeyPoints();
                    LoadAvailableVisitors();
                    NotifyCanExecuteChanged();
                }
            }
        }

        private void LoadKeyPoints()
        {
            if (_activeTracking == null) return;

            KeyPoints.Clear();

            foreach (var keyPoint in _activeTracking.KeyPoints)
            {
                var status = _trackingService.GetKeyPointStatus(_activeTracking, keyPoint);
                var dto = new KeyPointDTO(keyPoint, status);
                KeyPoints.Add(dto);
            }
        }

        private void LoadAvailableVisitors()
        {
            if (_activeTracking == null) return;

            AvailableVisitors.Clear();

            var registeredVisitors = _activeTracking.StartVisitorsIds;
            
            // Get all visitors who have already been added to ANY checkpoint
            var allCheckedVisitorIds = new HashSet<int>();
            
            foreach (var keyPoint in _activeTracking.KeyPoints)
            {
                if (keyPoint.CheckedVisitorsIds != null)
                {
                    foreach (var visitorId in keyPoint.CheckedVisitorsIds)
                    {
                        allCheckedVisitorIds.Add(visitorId);
                    }
                }
            }

            // Only show visitors who haven't been added to any checkpoint yet
            var availableIds = registeredVisitors.Except(allCheckedVisitorIds).ToList();

            foreach (var visitorId in availableIds)
            {
                var visitor = _touristService.GetById(visitorId);
                if (visitor != null)
                {
                    AvailableVisitors.Add(visitor);
                }
            }
        }

        private void RefreshActiveTourData()
        {
            if (_activeTracking != null)
            {
                _activeTracking = _trackingService.GetById(_activeTracking.Id);
                CurrentCheckpoint = _activeTracking.CurrentKeyPointName;

                LoadKeyPoints();
                LoadAvailableVisitors();
                NotifyCanExecuteChanged();
            }
        }

        private void NotifyCanExecuteChanged()
        {
            OnPropertyChanged(nameof(CanStartTour));
            OnPropertyChanged(nameof(CanMarkNextCheckpoint));
            OnPropertyChanged(nameof(CanCompleteTour));
            OnPropertyChanged(nameof(IsActiveTourVisible));
            OnPropertyChanged(nameof(NoActiveTourVisible));
        }

        private void StartTour(object parameter)
        {
            if (_activeTracking != null)
            {
                ShowMessage("You can only have one active tour at a time. Please complete the current tour first.",
                    "Active Tour Exists", MessageBoxImage.Warning);
                return;
            }

            var selectedTour = parameter as TourTrackingViewModel;

            if (selectedTour?.Tracking == null || selectedTour.Tracking.StartVisitorsIds.Count == 0)
            {
                ShowMessage("Cannot start tour. No visitors have booked this tour.",
                    "No Bookings", MessageBoxImage.Warning);
                return;
            }

            try
            {
                var tracking = selectedTour.Tracking;
                
                tracking.IsActive = true;
                tracking.CurrentKeyPointName = tracking.KeyPoints.FirstOrDefault()?.KeyPointName ?? "";

                var updatedTracking = _trackingService.Update(tracking);
                _activeTracking = updatedTracking;

                var tour = _tourService.GetById(tracking.TourId);
                ActiveTourTitle = $"Active: {tour.Name}";
                CurrentCheckpoint = tracking.CurrentKeyPointName;

                LoadKeyPoints();
                LoadAvailableVisitors();
                LoadTodaysTours();
                NotifyCanExecuteChanged();

                ShowMessage($"Tour '{tour.Name}' has been started successfully!",
                    "Tour Started", MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error starting tour: {ex.Message}",
                    "Error", MessageBoxImage.Error);
            }
        }

        private void MarkNextCheckpoint()
        {
            if (_activeTracking == null) return;

            try
            {
                var result = _trackingService.MarkNextKeyPointVisited(_activeTracking.Id);

                if (result != null)
                {
                    RefreshActiveTourData();

                    ShowMessage($"Moved to checkpoint: {CurrentCheckpoint}",
                        "Checkpoint Updated", MessageBoxImage.Information);

                    if (_trackingService.IsTourFinished(_activeTracking))
                    {
                        ShowMessage("Tour has reached the final checkpoint. You can now complete the tour.",
                            "Final Checkpoint Reached", MessageBoxImage.Information);
                    }
                }
                else
                {
                    ShowMessage("Could not advance to next checkpoint.",
                        "Error", MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error marking checkpoint: {ex.Message}",
                    "Error", MessageBoxImage.Error);
            }
        }

        private void AddVisitor(object parameter)
        {
            if (_activeTracking == null) return;

            if (int.TryParse(parameter?.ToString(), out int visitorId))
            {
                try
                {
                    var result = _trackingService.AddVisitorToTracking(_activeTracking.Id, visitorId);

                    if (result != null)
                    {
                        RefreshActiveTourData();

                        var visitor = _touristService.GetById(visitorId);
                        ShowMessage($"Visitor '{visitor?.Name}' has been added to checkpoint '{CurrentCheckpoint}'",
                            "Visitor Added", MessageBoxImage.Information);
                    }
                    else
                    {
                        ShowMessage("Could not add visitor to current checkpoint.",
                            "Error", MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage($"Error adding visitor: {ex.Message}",
                        "Error", MessageBoxImage.Error);
                }
            }
        }

        private void CompleteTour()
        {
            if (_activeTracking == null) return;

            if (!_trackingService.IsTourFinished(_activeTracking))
            {
                ShowMessage("You can only complete the tour after reaching the final checkpoint.",
                    "Cannot Complete Tour", MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to complete this tour?",
                "Complete Tour", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                EndTourOperation("completed");
            }
        }

        private void EndTourEarly()
        {
            if (_activeTracking == null) return;

            var result = MessageBox.Show("Are you sure you want to end this tour early?",
                "End Tour Early", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                EndTourOperation("ended");
            }
        }

        private void EndTourOperation(string action)
        {
            try
            {
                var endedTour = _trackingService.EndTour(_activeTracking.Id);

                if (endedTour != null)
                {
                    _activeTracking = null;
                    ActiveTourTitle = "No Active Tour";
                    CurrentCheckpoint = "";

                    KeyPoints.Clear();
                    AvailableVisitors.Clear();
                    LoadTodaysTours();
                    NotifyCanExecuteChanged();

                    ShowMessage($"Tour {action} successfully!",
                        $"Tour {char.ToUpper(action[0]) + action.Substring(1)}", MessageBoxImage.Information);
                }
                else
                {
                    ShowMessage($"Could not {action.ToLower()} the tour. Please try again.",
                        "Error", MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error {action.ToLower()} tour: {ex.Message}",
                    "Error", MessageBoxImage.Error);
            }
        }

        private void ShowMessage(string message, string title, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }
    }
}