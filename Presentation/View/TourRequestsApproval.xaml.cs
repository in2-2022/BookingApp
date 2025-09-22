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
                parsedLanguage.HasValue ? (int?)parsedLanguage.Value : null, // Assuming your TourRequestFilter accepts an int? for the language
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

                // had to do it to them because github got acting funny
                _viewModel.CheckAvailableDates(requestId);
                SetBlackoutDates();

                DatePickerPopup.IsOpen = true;
            }
        }

        private void ChooseDate(object sender, RoutedEventArgs e)
        {
            if (AvailableDatePicker.SelectedDate.HasValue)
            {
                DateTime selectedDate = AvailableDatePicker.SelectedDate.Value;
                _viewModel.ApproveRequestWithDate(selectedDate);

                DatePickerPopup.IsOpen = false;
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
    }
}
