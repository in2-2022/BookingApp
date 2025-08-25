using BookingApp.Model;
using BookingApp.Services;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Views
{
    public partial class LiveTour : UserControl, INotifyPropertyChanged
    {
        private readonly TourTrackingService _trackingService;
        private readonly TourService _tourService;
        private readonly VisitorService _touristService;

        private TourTrackingViewModel _activeTour;
        private TourTracking _activeTracking;
        
        public ObservableCollection<TourTrackingViewModel> Tours { get; set; }
        public ObservableCollection<KeyPointDTO> KeyPoints { get; set; }
        public ObservableCollection<Visitor> AvailableVisitors { get; set; }

        public LiveTour()
        {
            InitializeComponent();
            DataContext = this;
            
            _trackingService = new TourTrackingService();
            _tourService = new TourService();
            _touristService = new VisitorService();
            
            Tours = new ObservableCollection<TourTrackingViewModel>();
            KeyPoints = new ObservableCollection<KeyPointDTO>();
            AvailableVisitors = new ObservableCollection<Visitor>();
            
            LoadTodaysTours();
            CheckForActiveTour();
        }

        #region Properties

        private string _activeTourTitle = "No Active Tour";
        public string ActiveTourTitle
        {
            get => _activeTourTitle;
            set
            {
                _activeTourTitle = value;
                OnPropertyChanged(nameof(ActiveTourTitle));
            }
        }

        private string _currentCheckpoint = "";
        public string CurrentCheckpoint
        {
            get => _currentCheckpoint;
            set
            {
                _currentCheckpoint = value;
                OnPropertyChanged(nameof(CurrentCheckpoint));
            }
        }

        public bool CanStartTour => _activeTracking == null;

        public bool CanMarkNextCheckpoint => _activeTracking != null && !_trackingService.IsTourFinished(_activeTracking);

        public bool CanCompleteTour => _activeTracking != null;

        public Visibility IsActiveTourVisible => _activeTracking != null ? Visibility.Visible : Visibility.Collapsed;

        public Visibility NoActiveTourVisible => _activeTracking == null ? Visibility.Visible : Visibility.Collapsed;

        #endregion

        #region Methods

        private void LoadTodaysTours()
        {
            Tours.Clear();
    
            var todaysTrackings = _trackingService.GetByDate(DateTime.Now);
    
            foreach (var tracking in todaysTrackings.Where(t => 
                         t.StartDateTime.Date == DateTime.Now.Date && 
                         t.StartVisitorsIds.Count > 0))              
            {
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
                    
                    OnPropertyChanged(nameof(CanStartTour));
                    OnPropertyChanged(nameof(CanMarkNextCheckpoint));
                    OnPropertyChanged(nameof(CanCompleteTour));
                    OnPropertyChanged(nameof(IsActiveTourVisible));
                    OnPropertyChanged(nameof(NoActiveTourVisible));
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
            
            // Get visitors who are registered for this tour but haven't joined yet
            var registeredVisitors = _activeTracking.StartVisitorsIds;
            var currentKeyPointVisitors = new List<int>();
            
            // Get visitors who are already at the current checkpoint
            var currentKeyPoint = _activeTracking.KeyPoints
                .FirstOrDefault(kp => kp.KeyPointName == _activeTracking.CurrentKeyPointName);
            
            if (currentKeyPoint != null)
            {
                currentKeyPointVisitors = currentKeyPoint.CheckedVisitorsIds ?? new List<int>();
            }
            
            // Show visitors who haven't joined the current checkpoint yet
            var availableIds = registeredVisitors.Except(currentKeyPointVisitors).ToList();
            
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
                
                OnPropertyChanged(nameof(CanMarkNextCheckpoint));
                OnPropertyChanged(nameof(CanCompleteTour));
            }
        }

        #endregion

        #region Event Handlers

        private void StartTour_Click(object sender, RoutedEventArgs e)
        {
            if (_activeTracking != null)
            {
                MessageBox.Show("You can only have one active tour at a time. Please complete the current tour first.",
                    "Active Tour Exists", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var button = sender as Button;
            var selectedTour = button?.Tag as TourTrackingViewModel;
            
            if (selectedTour?.Tracking == null || selectedTour.Tracking.StartVisitorsIds.Count == 0)
            {
                MessageBox.Show("Cannot start tour. No visitors have booked this tour.",
                    "No Bookings", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Start the tour - this will mark it as active and set the first checkpoint
                var tracking = selectedTour.Tracking;
                tracking.IsActive = true;
                tracking.CurrentKeyPointName = tracking.KeyPoints.First().KeyPointName;
                
                _trackingService.Update(tracking);
                _activeTracking = tracking;
                
                var tour = _tourService.GetById(tracking.TourId);
                ActiveTourTitle = $"Active: {tour.Name}";
                CurrentCheckpoint = tracking.CurrentKeyPointName;
                
                LoadKeyPoints();
                LoadAvailableVisitors();
                LoadTodaysTours(); // Refresh the tours list
                
                OnPropertyChanged(nameof(CanStartTour));
                OnPropertyChanged(nameof(CanMarkNextCheckpoint));
                OnPropertyChanged(nameof(CanCompleteTour));
                OnPropertyChanged(nameof(IsActiveTourVisible));
                OnPropertyChanged(nameof(NoActiveTourVisible));
                
                MessageBox.Show($"Tour '{tour.Name}' has been started successfully!",
                    "Tour Started", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting tour: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkNextCheckpoint_Click(object sender, RoutedEventArgs e)
        {
            if (_activeTracking == null) return;

            try
            {
                var result = _trackingService.MarkNextKeyPointVisited(_activeTracking.Id);
                
                if (result != null)
                {
                    RefreshActiveTourData();
                    
                    MessageBox.Show($"Moved to checkpoint: {CurrentCheckpoint}",
                        "Checkpoint Updated", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Check if tour is now finished
                    if (_trackingService.IsTourFinished(_activeTracking))
                    {
                        MessageBox.Show("Tour has reached the final checkpoint. You can now complete the tour.",
                            "Final Checkpoint Reached", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Could not advance to next checkpoint.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking checkpoint: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddVisitor_Click(object sender, RoutedEventArgs e)
        {
            if (_activeTracking == null) return;

            var button = sender as Button;
            if (int.TryParse(button?.Tag?.ToString(), out int visitorId))
            {
                try
                {
                    var result = _trackingService.AddVisitorToTracking(_activeTracking.Id, visitorId);
                    
                    if (result != null)
                    {
                        RefreshActiveTourData();
                        
                        var visitor = _touristService.GetById(visitorId);
                        MessageBox.Show($"Visitor '{visitor?.Name}' has been added to checkpoint '{CurrentCheckpoint}'",
                            "Visitor Added", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Could not add visitor to current checkpoint.",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding visitor: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

     private void CompleteTour_Click(object sender, RoutedEventArgs e)
{
    if (_activeTracking == null) return;

    var result = MessageBox.Show("Are you sure you want to complete this tour?",
        "Complete Tour", MessageBoxButton.YesNo, MessageBoxImage.Question);

    if (result == MessageBoxResult.Yes)
    {
        try
        {
            // This will now only mark as inactive, not delete
            var completedTour = _trackingService.EndTour(_activeTracking.Id);
            
            if (completedTour != null)
            {
                _activeTracking = null;
                ActiveTourTitle = "No Active Tour";
                CurrentCheckpoint = "";
                
                KeyPoints.Clear();
                AvailableVisitors.Clear();
                LoadTodaysTours(); // Refresh the tours list
                
                OnPropertyChanged(nameof(CanStartTour));
                OnPropertyChanged(nameof(CanMarkNextCheckpoint));
                OnPropertyChanged(nameof(CanCompleteTour));
                OnPropertyChanged(nameof(IsActiveTourVisible));
                OnPropertyChanged(nameof(NoActiveTourVisible));
                
                MessageBox.Show("Tour completed successfully!",
                    "Tour Completed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Could not complete the tour. Please try again.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error completing tour: {ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

private void EndTourEarly_Click(object sender, RoutedEventArgs e)
{
    if (_activeTracking == null) return;

    var result = MessageBox.Show("Are you sure you want to end this tour early?",
        "End Tour Early", MessageBoxButton.YesNo, MessageBoxImage.Question);

    if (result == MessageBoxResult.Yes)
    {
        try
        {
            // This will now only mark as inactive, not delete
            var endedTour = _trackingService.EndTour(_activeTracking.Id);
            
            if (endedTour != null)
            {
                _activeTracking = null;
                ActiveTourTitle = "No Active Tour";
                CurrentCheckpoint = "";
                
                KeyPoints.Clear();
                AvailableVisitors.Clear();
                LoadTodaysTours(); // Refresh the tours list
                
                OnPropertyChanged(nameof(CanStartTour));
                OnPropertyChanged(nameof(CanMarkNextCheckpoint));
                OnPropertyChanged(nameof(CanCompleteTour));
                OnPropertyChanged(nameof(IsActiveTourVisible));
                OnPropertyChanged(nameof(NoActiveTourVisible));
                
                MessageBox.Show("Tour ended successfully!",
                    "Tour Ended", MessageBoxButton.OK, MessageBoxImage.Information);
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
        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}