using BookingApp.Model;
using BookingApp.Services;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View.GuideView
{
    /// <summary>
    /// Interaction logic for TourRequestsApprove.xaml
    /// </summary>
    public partial class TourRequestsApproval : Page
    {
        private readonly TourRequestsApprovalViewModel _viewModel;
        
        public TourRequestsApproval()
        {
            InitializeComponent();
            _viewModel = new TourRequestsApprovalViewModel();
            this.DataContext = _viewModel;
            InitializeTimePickerComboBoxes();
        }

        private void InitializeTimePickerComboBoxes()
        {
            // Populate Hour ComboBox (00-23 for 24-hour format)
            for (int hour = 0; hour <= 23; hour++)
            {
                HourComboBox.Items.Add(hour.ToString("D2"));
            }
            HourComboBox.SelectedIndex = 9; // Default to 09:00 (9 AM)

            // Populate Minute ComboBox (00, 15, 30, 45)
            string[] minutes = { "00", "15", "30", "45" };
            foreach (string minute in minutes)
            {
                MinuteComboBox.Items.Add(minute);
            }
            MinuteComboBox.SelectedIndex = 0; // Default to 00
        }

        public void SearchRequests(object sender, RoutedEventArgs e)
        {
            var languageString = languageComboBox.SelectedValue?.ToString();
            Language? parsedLanguage = null;

            if (!string.IsNullOrEmpty(languageString) && Enum.TryParse<Language>(languageString, out var lang))
            {
                parsedLanguage = lang;
            }

            string location = string.IsNullOrEmpty(locationTextBox.Text) ? null : locationTextBox.Text;
            int? maxTourists = int.TryParse(maxTouristsTextBox.Text, out int touristsResult) ? touristsResult : (int?)null;

            DateTime? earliestDate = earliestDatePicker.SelectedDate?.Date;
            DateTime? latestDate = latestDatePicker.SelectedDate?.Date;

            var tourFilter = new TourRequestFilter(
                location,
                parsedLanguage.HasValue ? (int?)parsedLanguage.Value : null,
                maxTourists,
                earliestDate,
                latestDate
            );

            _viewModel.FilterTourRequests(tourFilter);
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

        public void ApproveRequest(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                var requestId = Convert.ToInt32(btn.Tag);

                _viewModel.CheckAvailableDates(requestId);
                SetBlackoutDates();

                // Reset time picker to default values
                HourComboBox.SelectedIndex = 9; // 09:00
                MinuteComboBox.SelectedIndex = 0; // 00 minutes

                DatePickerPopup.IsOpen = true;
            }
        }

        private void ChooseDateTime(object sender, RoutedEventArgs e)
        {
            if (AvailableDatePicker.SelectedDate.HasValue && 
                HourComboBox.SelectedItem != null && 
                MinuteComboBox.SelectedItem != null)
            {
                try
                {
                    DateTime selectedDate = AvailableDatePicker.SelectedDate.Value.Date;
                    
                    // Parse time components (24-hour format)
                    int hour = int.Parse(HourComboBox.SelectedItem.ToString());
                    int minute = int.Parse(MinuteComboBox.SelectedItem.ToString());
                    
                    // Combine date and time
                    DateTime selectedDateTime = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, hour, minute, 0);
                    
                    // Validate that the selected time is in the future
                    if (selectedDateTime <= DateTime.Now)
                    {
                        MessageBox.Show("Please select a date and time in the future.", 
                            "Invalid Time", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    
                    _viewModel.ApproveRequestWithDateTime(selectedDateTime);
                    DatePickerPopup.IsOpen = false;
                    
                    MessageBox.Show($"Tour request approved for {selectedDateTime:yyyy-MM-dd HH:mm}", 
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing date and time: {ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select both date and time before confirming.", 
                    "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CloseDatePickerPopup(object sender, RoutedEventArgs e)
        {
            DatePickerPopup.IsOpen = false;
        }

        public void BackToMainMenu(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public void SetBlackoutDates()
        {
            var firstDate = _viewModel.FirstDate;
            var lastDate = _viewModel.LastDate;

            AvailableDatePicker.DisplayDateStart = firstDate;
            AvailableDatePicker.DisplayDateEnd = lastDate;

            AvailableDatePicker.BlackoutDates.Clear();

            DateTime current = firstDate;
            while (current <= lastDate)
            {
                if (_viewModel.UnavailableDates.Any(x => x.Day == current.Day))
                {
                    AvailableDatePicker.BlackoutDates.Add(new CalendarDateRange(current));
                }
                current = current.AddDays(1);
            }
        }

        // Keep the old method for backward compatibility (renamed the new one)
        private void ChooseDate(object sender, RoutedEventArgs e)
        {
            ChooseDateTime(sender, e);
        }
    }
}