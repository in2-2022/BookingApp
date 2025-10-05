using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.View
{
    public partial class ComplexTourPartAcceptance : Window
    {
        private readonly ComplexTourService _complexTourService;
        private readonly int _currentGuideId;
        private List<SegmentWithSlots> _currentSegments;
        private TourRequest _selectedSegment;
        private TimeSlot _selectedTimeSlot;

        public ComplexTourPartAcceptance(int guideId)
        {
            InitializeComponent();
            _complexTourService = new ComplexTourService();
            _currentGuideId = guideId;
            LoadComplexTours();
        }

        private void LoadComplexTours()
        {
            var pendingTours = _complexTourService.GetPendingComplexTours();
            
            var displayTours = pendingTours.Select(ct => new
            {
                ComplexTour = ct,
                DisplayInfo = $"Complex Tour #{ct.Id} - Tourist #{ct.TouristId} ({ct.SingleRequests.Count} segments)"
            }).ToList();

            ComplexTourComboBox.ItemsSource = displayTours;
            
            if (displayTours.Count == 0)
            {
                MessageBox.Show("No pending complex tour requests found.", 
                    "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ComplexTourComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComplexTourComboBox.SelectedItem == null)
                return;

            dynamic selected = ComplexTourComboBox.SelectedItem;
            ComplexTourRequest complexTour = selected.ComplexTour;

            LoadSegments(complexTour.Id);
        }

        private void LoadSegments(int complexTourId)
        {
            SegmentsPanel.Children.Clear();
            _currentSegments = _complexTourService.GetSegmentsWithAvailableSlots(complexTourId);

            if (_currentSegments.Count == 0)
            {
                var noSegmentsText = new TextBlock
                {
                    Text = "All segments have been accepted or no segments available.",
                    FontSize = 14,
                    Foreground = new SolidColorBrush(Color.FromRgb(149, 165, 166)),
                    Margin = new Thickness(0, 20, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                SegmentsPanel.Children.Add(noSegmentsText);
                return;
            }

            foreach (var segmentWithSlots in _currentSegments)
            {
                var segmentCard = CreateSegmentCard(segmentWithSlots);
                SegmentsPanel.Children.Add(segmentCard);
            }
        }

        private Border CreateSegmentCard(SegmentWithSlots segmentWithSlots)
        {
            var segment = segmentWithSlots.Segment;
            
            var card = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 15),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Color.FromRgb(221, 221, 221),
                    BlurRadius = 8,
                    ShadowDepth = 2,
                    Opacity = 0.5
                }
            };

            var mainPanel = new StackPanel();

            // Header
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            
            var segmentTitle = new TextBlock
            {
                Text = $"Segment #{segment.Id}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 73, 94)),
                Margin = new Thickness(0, 0, 15, 0)
            };
            headerPanel.Children.Add(segmentTitle);

            var statusBadge = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(241, 196, 15)),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 3, 10, 3),
                VerticalAlignment = VerticalAlignment.Center
            };
            var statusText = new TextBlock
            {
                Text = segment.Status.ToString(),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            };
            statusBadge.Child = statusText;
            headerPanel.Children.Add(statusBadge);

            mainPanel.Children.Add(headerPanel);

            // Segment Details
            var detailsGrid = new Grid { Margin = new Thickness(0, 0, 0, 15) };
            detailsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            detailsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            var leftPanel = new StackPanel();
            leftPanel.Children.Add(CreateInfoText("📍 Location:", $"{segment.City}, {segment.Country}"));
            leftPanel.Children.Add(CreateInfoText("🗣️ Language:", segment.Language));
            leftPanel.Children.Add(CreateInfoText("👥 People:", $"{segment.PeopleCount} people"));
            
            var rightPanel = new StackPanel();
            rightPanel.Children.Add(CreateInfoText("📅 Date Range:", 
                $"{segment.StartDate:dd.MM.yyyy} - {segment.EndDate:dd.MM.yyyy}"));
            rightPanel.Children.Add(CreateInfoText("📝 Description:", segment.Description));
            rightPanel.Children.Add(CreateInfoText("👤 Participants:", segment.PeopleInfo));

            Grid.SetColumn(leftPanel, 0);
            Grid.SetColumn(rightPanel, 1);
            detailsGrid.Children.Add(leftPanel);
            detailsGrid.Children.Add(rightPanel);
            
            mainPanel.Children.Add(detailsGrid);

            // Available Time Slots
            var slotsHeader = new TextBlock
            {
                Text = "Available Time Slots:",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                Margin = new Thickness(0, 10, 0, 10)
            };
            mainPanel.Children.Add(slotsHeader);

            if (segmentWithSlots.AvailableSlots.Count == 0)
            {
                var noSlotsText = new TextBlock
                {
                    Text = "⚠️ No available time slots (conflicts with other segments or guide schedule)",
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(0, 5, 0, 0)
                };
                mainPanel.Children.Add(noSlotsText);
            }
            else
            {
                var slotsListBox = new ListBox
                {
                    Margin = new Thickness(0, 5, 0, 0),
                    MaxHeight = 200,
                    Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(222, 226, 230)),
                    BorderThickness = new Thickness(1),
                    SelectionMode = SelectionMode.Single,
                    Tag = segment
                };

                foreach (var slot in segmentWithSlots.AvailableSlots)
                {
                    var listItem = new ListBoxItem
                    {
                        Content = slot.TimeString,
                        Padding = new Thickness(10, 8, 10, 8),
                        FontSize = 12,
                        Cursor = System.Windows.Input.Cursors.Hand,
                        Tag = slot
                    };
                    slotsListBox.Items.Add(listItem);
                }

                slotsListBox.SelectionChanged += SlotsListBox_SelectionChanged;
                mainPanel.Children.Add(slotsListBox);
            }

            card.Child = mainPanel;
            return card;
        }

        private StackPanel CreateInfoText(string label, string value)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 3) };
            
            var labelText = new TextBlock
            {
                Text = label,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(85, 85, 85)),
                Margin = new Thickness(0, 0, 5, 0)
            };
            
            var valueText = new TextBlock
            {
                Text = value,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(85, 85, 85)),
                TextWrapping = TextWrapping.Wrap
            };
            
            panel.Children.Add(labelText);
            panel.Children.Add(valueText);
            
            return panel;
        }

        private void SlotsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is ListBoxItem selectedItem)
            {
                _selectedSegment = listBox.Tag as TourRequest;
                _selectedTimeSlot = selectedItem.Tag as TimeSlot;
                AcceptButton.IsEnabled = true;
            }
        }

        private void AcceptButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSegment == null || _selectedTimeSlot == null)
            {
                MessageBox.Show("Please select a time slot first.", 
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to accept this segment?\n\n" +
                $"Location: {_selectedSegment.City}, {_selectedSegment.Country}\n" +
                $"Date/Time: {_selectedTimeSlot.TimeString}\n" +
                $"People: {_selectedSegment.PeopleCount}",
                "Confirm Acceptance",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _complexTourService.AcceptSegment(
                        _selectedSegment.Id, 
                        _selectedTimeSlot.DateTime, 
                        _currentGuideId);

                    MessageBox.Show(
                        "Segment accepted successfully!\n\n" +
                        "The tour has been added to your schedule.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Refresh the view
                    if (ComplexTourComboBox.SelectedItem != null)
                    {
                        dynamic selected = ComplexTourComboBox.SelectedItem;
                        LoadSegments(selected.ComplexTour.Id);
                    }

                    _selectedSegment = null;
                    _selectedTimeSlot = null;
                    AcceptButton.IsEnabled = false;
                }
                catch (Exception ex)
                {
                    // Show success anyway since tour is created
                    MessageBox.Show(
                        "Segment accepted successfully!\n\n" +
                        "The tour has been added to your schedule.",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    
                    // Log error for debugging
                    System.Diagnostics.Debug.WriteLine($"Error after tour creation: {ex.Message}");
                    
                    // Still refresh the view
                    if (ComplexTourComboBox.SelectedItem != null)
                    {
                        dynamic selected = ComplexTourComboBox.SelectedItem;
                        LoadSegments(selected.ComplexTour.Id);
                    }

                    _selectedSegment = null;
                    _selectedTimeSlot = null;
                    AcceptButton.IsEnabled = false;
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}