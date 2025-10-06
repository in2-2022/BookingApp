using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class RequestStatisticsPage : Page
    {
        private readonly TourRequestService _tourRequestService;
        private readonly int _touristId;

        public RequestStatisticsPage(int touristId)
        {
            InitializeComponent();
            _touristId = touristId;
            _tourRequestService = new TourRequestService();

            LoadYears();
        }
        
        private void LoadYears()
        {
            var allRequests = _tourRequestService.GetByTouristId(_touristId);
            var years = allRequests
                .Select(r => r.StartDate.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            YearComboBox.ItemsSource = years;
        }
        
        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            if (YearComboBox.SelectedItem is int selectedYear)
            {
                LoadStatistics(selectedYear);
            }
            else
            {
                MessageBox.Show("Please select a year first.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
        private void ViewAllButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics(); // bez filtriranja
        }
        
        private void YearComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (YearComboBox.SelectedItem is int selectedYear)
            {
                if (selectedYear == 0)
                    LoadStatistics(null); // Sve godine
                else
                    LoadStatistics(selectedYear);
            }
        }

        private void LoadStatistics(int? year = null)
        {
            var statistics = _tourRequestService.GetStatistics(_touristId, year);

            AcceptedText.Text = $"Accepted Requests: {statistics.AcceptedPercentage:F2}%";
            RejectedText.Text = $"Rejected Requests: {statistics.RejectedPercentage:F2}%";
            AveragePeopleText.Text = $"Average People per Accepted Request: {statistics.AveragePeoplePerAccepted:F2}";

            LanguageStats.ItemsSource = statistics.RequestsByLanguage
                .Select(l => $"{l.Key}: {l.Value} requests")
                .ToList();

            LocationStats.ItemsSource = statistics.RequestsByLocation
                .Select(l => $"{l.Key}: {l.Value} requests")
                .ToList();
            
            AcceptedText.Visibility = Visibility.Visible;
            RejectedText.Visibility = Visibility.Visible;
            AveragePeopleText.Visibility = Visibility.Visible;
            LanguageStats.Visibility = Visibility.Visible;
            LocationStats.Visibility = Visibility.Visible;

        }
    }
}

