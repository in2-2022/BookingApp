using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View.GuideView
{
    public partial class ComplexTourSegmentPage : Page
    {
        private ComplexTourSegmentViewModel _viewModel;

        public ComplexTourSegmentPage()
        {
            InitializeComponent();
            _viewModel = new ComplexTourSegmentViewModel();
            DataContext = _viewModel;
            
            // Initialize with hardcoded data
            InitializeHardcodedData();
        }

        private void InitializeHardcodedData()
        {
            _viewModel.LoadHardcodedData();
        }

        private void ComplexTourComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComplexTourComboBox.SelectedItem is ComplexTourRequest selectedTour)
            {
                _viewModel.LoadSegmentsForTour(selectedTour.Id);
                TourInfoText.Text = $"Tourist: {selectedTour.TouristName} | Segments: {selectedTour.SingleRequests.Count} | Status: {selectedTour.Status}";
                TourInfoText.Visibility = Visibility.Visible;
                NoSegmentsPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                NoSegmentsPanel.Visibility = Visibility.Visible;
                TourInfoText.Visibility = Visibility.Collapsed;
            }
        }

        private void TimeSlot_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is TimeSlot selectedTimeSlot)
            {
                // Find the corresponding segment
                var segment = FindSegmentForTimeSlot(listBox);
                if (segment != null)
                {
                    segment.SelectedTimeSlot = selectedTimeSlot;
                    segment.IsSelected = true;
                }
            }
        }

        private SegmentViewModel FindSegmentForTimeSlot(ListBox listBox)
        {
            // Walk up the visual tree to find the parent Border that contains the segment data
            var parent = listBox.Parent;
            while (parent != null)
            {
                if (parent is FrameworkElement fe && fe.DataContext is SegmentViewModel segment)
                {
                    return segment;
                }
                
                if (parent is FrameworkElement element)
                    parent = element.Parent;
                else
                    break;
            }
            return null;
        }

        private void AcceptSegment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is SegmentViewModel segment)
            {
                // Check if segment can be accepted
                if (!segment.CanAccept)
                {
                    string message = "Cannot accept this segment: ";
                    if (!segment.IsSelected || segment.SelectedTimeSlot == null)
                        message += "Please select a time slot first.";
                    else if (!segment.CanGuideAccept)
                        message += "You have already accepted one segment from this complex tour.";
                    else if (segment.IsAcceptedByGuide)
                        message += "This segment is already accepted by you.";

                    MessageBox.Show(message, "Cannot Accept Segment", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Accept segment: {segment.Request.Location}\n" +
                    $"Time: {segment.SelectedTimeSlot.DisplayText}\n" +
                    $"Tourists: {segment.Request.NumberOfTourists}\n" +
                    $"Language: {segment.Request.Language}\n\n" +
                    $"Note: Accepting this segment will prevent you from accepting other segments in this complex tour.\n\n" +
                    $"Are you sure you want to accept this segment?",
                    "Confirm Segment Acceptance",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _viewModel.AcceptSegment(segment);
                        
                        MessageBox.Show(
                            $"Successfully accepted segment: {segment.Request.Location}\n" +
                            $"Date: {segment.SelectedTimeSlot.StartTime:dd/MM/yyyy}\n" +
                            $"Time: {segment.SelectedTimeSlot.StartTime:HH:mm} - {segment.SelectedTimeSlot.EndTime:HH:mm}\n" +
                            $"You are now responsible for this part of the tour.\n\n" +
                            $"Other segments in this complex tour are no longer available for acceptance.",
                            "Segment Accepted",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Error accepting segment: {ex.Message}\n\n" +
                            "Please try again or contact support if the problem persists.",
                            "Acceptance Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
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
    }

    // Domain Models
    public enum TourRequestStatus
    {
        OnHold,
        Approved,
        Invalid
    }

    public class TourRequest
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }
        public string Language { get; set; }
        public int NumberOfTourists { get; set; }
        public string Description { get; set; }
        public TourRequestStatus Status { get; set; }
        public DateTime ChosenDate { get; set; }
    }

    public class ComplexTourRequest
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public List<int> SingleRequests { get; set; } = new List<int>();
        public TourRequestStatus Status { get; set; }
        public string TouristName { get; set; }
        
        public string DisplayName => $"Complex Tour #{Id} - {TouristName} ({SingleRequests.Count} segments)";
    }

    public class TimeSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }

        public string DisplayText => $"{StartTime:dd/MM HH:mm}-{EndTime:HH:mm}";
    }

    public class SegmentViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;
        private TimeSlot _selectedTimeSlot;
        private bool _isAcceptedByGuide;
        private bool _canGuideAccept = true;

        public TourRequest Request { get; set; }
        public ObservableCollection<TimeSlot> AvailableTimeSlots { get; set; } = new ObservableCollection<TimeSlot>();

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                    OnPropertyChanged(nameof(CanAccept));
                }
            }
        }

        public TimeSlot SelectedTimeSlot
        {
            get => _selectedTimeSlot;
            set
            {
                if (_selectedTimeSlot != value)
                {
                    _selectedTimeSlot = value;
                    OnPropertyChanged(nameof(SelectedTimeSlot));
                    OnPropertyChanged(nameof(CanAccept));
                }
            }
        }

        public bool IsAcceptedByGuide
        {
            get => _isAcceptedByGuide;
            set
            {
                if (_isAcceptedByGuide != value)
                {
                    _isAcceptedByGuide = value;
                    OnPropertyChanged(nameof(IsAcceptedByGuide));
                    OnPropertyChanged(nameof(CanAccept));
                    OnPropertyChanged(nameof(StatusText));
                }
            }
        }

        public bool CanGuideAccept
        {
            get => _canGuideAccept;
            set
            {
                if (_canGuideAccept != value)
                {
                    _canGuideAccept = value;
                    OnPropertyChanged(nameof(CanGuideAccept));
                    OnPropertyChanged(nameof(CanAccept));
                }
            }
        }

        public bool CanAccept => IsSelected && SelectedTimeSlot != null && CanGuideAccept && !IsAcceptedByGuide;

        public string StatusText
        {
            get
            {
                if (IsAcceptedByGuide) return "Accepted by You";
                if (!CanGuideAccept) return "One Segment Already Accepted";
                return "Available";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Main ViewModel
    public class ComplexTourSegmentViewModel : INotifyPropertyChanged
    {
        private ComplexTourRequest _selectedComplexTour;
        private ObservableCollection<SegmentViewModel> _segments = new ObservableCollection<SegmentViewModel>();

        // Hardcoded data repositories
        private List<TourRequest> _allRequests = new List<TourRequest>();
        private List<ComplexTourRequest> _complexTours = new List<ComplexTourRequest>();
        private List<DateTime> _approvedDates = new List<DateTime>();

        public ObservableCollection<ComplexTourRequest> ComplexTours { get; set; } = new ObservableCollection<ComplexTourRequest>();
        
        public ComplexTourRequest SelectedComplexTour
        {
            get => _selectedComplexTour;
            set
            {
                if (_selectedComplexTour != value)
                {
                    _selectedComplexTour = value;
                    OnPropertyChanged(nameof(SelectedComplexTour));
                }
            }
        }

        public ObservableCollection<SegmentViewModel> Segments
        {
            get => _segments;
            set
            {
                if (_segments != value)
                {
                    _segments = value;
                    OnPropertyChanged(nameof(Segments));
                }
            }
        }

        public void LoadHardcodedData()
        {
            // Initialize hardcoded tour requests
            _allRequests = new List<TourRequest>
            {
                new TourRequest { Id = 1, Location = "Paris", EarliestDate = DateTime.Today.AddDays(5), LatestDate = DateTime.Today.AddDays(15), Language = "English", NumberOfTourists = 4, Description = "Historic Paris walking tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 2, Location = "Lyon", EarliestDate = DateTime.Today.AddDays(7), LatestDate = DateTime.Today.AddDays(17), Language = "English", NumberOfTourists = 4, Description = "Culinary tour of Lyon", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 3, Location = "Nice", EarliestDate = DateTime.Today.AddDays(10), LatestDate = DateTime.Today.AddDays(20), Language = "English", NumberOfTourists = 4, Description = "French Riviera experience", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 4, Location = "Berlin", EarliestDate = DateTime.Today.AddDays(3), LatestDate = DateTime.Today.AddDays(13), Language = "German", NumberOfTourists = 6, Description = "Berlin history tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 5, Location = "Munich", EarliestDate = DateTime.Today.AddDays(5), LatestDate = DateTime.Today.AddDays(15), Language = "German", NumberOfTourists = 6, Description = "Bavarian culture tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 6, Location = "Rome", EarliestDate = DateTime.Today.AddDays(12), LatestDate = DateTime.Today.AddDays(22), Language = "Italian", NumberOfTourists = 8, Description = "Ancient Rome exploration", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 7, Location = "Florence", EarliestDate = DateTime.Today.AddDays(14), LatestDate = DateTime.Today.AddDays(24), Language = "Italian", NumberOfTourists = 8, Description = "Renaissance art tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 8, Location = "Barcelona", EarliestDate = DateTime.Today.AddDays(6), LatestDate = DateTime.Today.AddDays(16), Language = "Spanish", NumberOfTourists = 5, Description = "Gaudí architecture tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 9, Location = "Seville", EarliestDate = DateTime.Today.AddDays(8), LatestDate = DateTime.Today.AddDays(18), Language = "Spanish", NumberOfTourists = 5, Description = "Flamenco and history tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 10, Location = "Madrid", EarliestDate = DateTime.Today.AddDays(11), LatestDate = DateTime.Today.AddDays(21), Language = "Spanish", NumberOfTourists = 5, Description = "Royal Madrid experience", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 11, Location = "Amsterdam", EarliestDate = DateTime.Today.AddDays(9), LatestDate = DateTime.Today.AddDays(19), Language = "Dutch", NumberOfTourists = 3, Description = "Canal district walking tour", Status = TourRequestStatus.OnHold },
                new TourRequest { Id = 12, Location = "Bruges", EarliestDate = DateTime.Today.AddDays(13), LatestDate = DateTime.Today.AddDays(23), Language = "Dutch", NumberOfTourists = 3, Description = "Medieval Bruges exploration", Status = TourRequestStatus.OnHold }            };

            // Initialize complex tour requests
            _complexTours = new List<ComplexTourRequest>
            {
                new ComplexTourRequest { Id = 1, TouristId = 101, TouristName = "Smith Family", SingleRequests = new List<int> { 1, 2, 3 }, Status = TourRequestStatus.OnHold },
                new ComplexTourRequest { Id = 2, TouristId = 102, TouristName = "Johnson Group", SingleRequests = new List<int> { 4, 5 }, Status = TourRequestStatus.OnHold },
                new ComplexTourRequest { Id = 3, TouristId = 103, TouristName = "Williams Tour", SingleRequests = new List<int> { 6, 7 }, Status = TourRequestStatus.OnHold },
                new ComplexTourRequest { Id = 4, TouristId = 104, TouristName = "Garcia Explorer", SingleRequests = new List<int> { 8, 9, 10 }, Status = TourRequestStatus.OnHold },
                new ComplexTourRequest { Id = 5, TouristId = 105, TouristName = "Van Der Berg Party", SingleRequests = new List<int> { 11, 12 }, Status = TourRequestStatus.OnHold }                
            };

            // Already approved dates (from other requests)
            _approvedDates = new List<DateTime>
            {
                DateTime.Today.AddDays(8) // Munich tour already approved
            };

            ComplexTours.Clear();
            foreach (var tour in _complexTours.Where(t => t.Status == TourRequestStatus.OnHold))
            {
                ComplexTours.Add(tour);
            }
        }

        public void LoadSegmentsForTour(int complexTourId)
        {
            var complexTour = _complexTours.FirstOrDefault(ct => ct.Id == complexTourId);
            if (complexTour == null) return;

            Segments.Clear();

            // Check if guide has already accepted any segment in this complex tour
            bool hasAcceptedSegment = false;
            foreach (var requestId in complexTour.SingleRequests)
            {
                var request = _allRequests.FirstOrDefault(r => r.Id == requestId);
                if (request?.Status == TourRequestStatus.Approved)
                {
                    hasAcceptedSegment = true;
                    break;
                }
            }

            foreach (var requestId in complexTour.SingleRequests)
            {
                var request = _allRequests.FirstOrDefault(r => r.Id == requestId);
                if (request == null) continue;

                var segment = new SegmentViewModel
                {
                    Request = request,
                    IsAcceptedByGuide = request.Status == TourRequestStatus.Approved,
                    CanGuideAccept = !hasAcceptedSegment || request.Status == TourRequestStatus.Approved
                };

                // Generate all available time slots (no restrictions)
                GenerateAllTimeSlots(segment);

                Segments.Add(segment);
            }

            OnPropertyChanged(nameof(Segments));
        }

        private void GenerateAllTimeSlots(SegmentViewModel segment)
        {
            var request = segment.Request;
            var availableSlots = new List<TimeSlot>();

            // Generate time slots for each day in the date range
            for (var date = request.EarliestDate; date <= request.LatestDate; date = date.AddDays(1))
            {
                // Generate morning slot
                availableSlots.Add(new TimeSlot
                {
                    StartTime = date.Date.AddHours(9),
                    EndTime = date.Date.AddHours(13),
                    Description = "Morning Tour",
                    IsAvailable = true
                });

                // Generate afternoon slot
                availableSlots.Add(new TimeSlot
                {
                    StartTime = date.Date.AddHours(14),
                    EndTime = date.Date.AddHours(18),
                    Description = "Afternoon Tour",
                    IsAvailable = true
                });
            }

            segment.AvailableTimeSlots.Clear();
            foreach (var slot in availableSlots)
            {
                segment.AvailableTimeSlots.Add(slot);
            }
        }

        public void AcceptSegment(SegmentViewModel segment)
        {
            if (segment.SelectedTimeSlot == null) 
            {
                throw new InvalidOperationException("No time slot selected");
            }

            if (!segment.CanAccept)
            {
                throw new InvalidOperationException("Segment cannot be accepted at this time");
            }

            // Update the request status
            segment.Request.Status = TourRequestStatus.Approved;
            segment.Request.ChosenDate = segment.SelectedTimeSlot.StartTime;

            // Add to approved dates
            if (!_approvedDates.Contains(segment.SelectedTimeSlot.StartTime.Date))
            {
                _approvedDates.Add(segment.SelectedTimeSlot.StartTime.Date);
            }

            // Refresh segments to update availability for other segments
            if (SelectedComplexTour != null)
            {
                LoadSegmentsForTour(SelectedComplexTour.Id);
            }

            // Update complex tour status if needed
            UpdateComplexTourStatus(SelectedComplexTour);
        }

        private void UpdateComplexTourStatus(ComplexTourRequest complexTour)
        {
            if (complexTour == null) return;

            var allApproved = true;
            var anyInvalid = false;

            foreach (var requestId in complexTour.SingleRequests)
            {
                var request = _allRequests.FirstOrDefault(r => r.Id == requestId);
                if (request == null) continue;

                if (request.Status == TourRequestStatus.Invalid)
                {
                    anyInvalid = true;
                    break;
                }
                else if (request.Status != TourRequestStatus.Approved)
                {
                    allApproved = false;
                }
            }

            if (anyInvalid)
            {
                complexTour.Status = TourRequestStatus.Invalid;
            }
            else if (allApproved)
            {
                complexTour.Status = TourRequestStatus.Approved;
            }
            else
            {
                complexTour.Status = TourRequestStatus.OnHold;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}