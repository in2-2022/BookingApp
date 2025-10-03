using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;

namespace BookingApp.View
{
    public partial class TourRequestStatisticsPage : Page
    {
        private readonly TourRequestService _tourRequestService;
        private List<string> _locations;
        private List<string> _languages;
        private List<int> _years;

        public TourRequestStatisticsPage()
        {
            InitializeComponent();
            _tourRequestService = new TourRequestService();
            LoadFilters();
            LoadStatistics();
        }

        private void LoadFilters()
        {
            // Load locations
            _locations = _tourRequestService.GetAllLocations();
            var locationItems = new List<string> { "All Locations" };
            locationItems.AddRange(_locations);
            LocationComboBox.ItemsSource = locationItems;
            LocationComboBox.SelectedIndex = 0;

            // Load languages
            _languages = _tourRequestService.GetAllLanguages();
            var languageItems = new List<string> { "All Languages" };
            languageItems.AddRange(_languages);
            LanguageComboBox.ItemsSource = languageItems;
            LanguageComboBox.SelectedIndex = 0;

            // Load years
            _years = _tourRequestService.GetAvailableYears();
            var yearItems = new List<string> { "All Years" };
            yearItems.AddRange(_years.Select(y => y.ToString()));
            YearComboBox.ItemsSource = yearItems;
            YearComboBox.SelectedIndex = 0;
        }

        private void LoadStatistics()
        {
            // Get selected filters
            string selectedLocation = LocationComboBox.SelectedIndex > 0 
                ? LocationComboBox.SelectedItem.ToString() 
                : null;

            string selectedLanguage = LanguageComboBox.SelectedIndex > 0 
                ? LanguageComboBox.SelectedItem.ToString() 
                : null;

            int? selectedYear = YearComboBox.SelectedIndex > 0 
                ? int.Parse(YearComboBox.SelectedItem.ToString()) 
                : (int?)null;

            // Get statistics
            var stats = _tourRequestService.GetStatistics(selectedLocation, selectedLanguage, selectedYear);

            // Update summary
            SelectedLocationText.Text = stats.Location;
            SelectedLanguageText.Text = stats.Language;
            TotalRequestsText.Text = stats.TotalRequests.ToString();

            // Update statistics list
            List<StatisticItem> statisticItems = new List<StatisticItem>();

            if (selectedYear.HasValue)
            {
                // Monthly statistics
                StatisticsTitle.Text = $"Monthly Statistics for {selectedYear.Value}";
                
                if (stats.MonthlyStats.Any())
                {
                    var maxCount = stats.MonthlyStats.Values.Max();
                    
                    for (int month = 1; month <= 12; month++)
                    {
                        if (stats.MonthlyStats.ContainsKey(month))
                        {
                            statisticItems.Add(new StatisticItem
                            {
                                Period = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month),
                                Count = stats.MonthlyStats[month],
                                MaxCount = maxCount
                            });
                        }
                    }
                }
            }
            else
            {
                // Yearly statistics
                StatisticsTitle.Text = "Yearly Statistics";
                
                if (stats.YearlyStats.Any())
                {
                    var maxCount = stats.YearlyStats.Values.Max();
                    
                    foreach (var yearStat in stats.YearlyStats.OrderBy(y => y.Key))
                    {
                        statisticItems.Add(new StatisticItem
                        {
                            Period = yearStat.Key.ToString(),
                            Count = yearStat.Value,
                            MaxCount = maxCount
                        });
                    }
                }
            }

            // Display results
            if (statisticItems.Any())
            {
                StatisticsListView.ItemsSource = statisticItems;
                StatisticsListView.Visibility = Visibility.Visible;
                NoDataText.Visibility = Visibility.Collapsed;
            }
            else
            {
                StatisticsListView.Visibility = Visibility.Collapsed;
                NoDataText.Visibility = Visibility.Visible;
            }
        }

        private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadStatistics();
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            LocationComboBox.SelectedIndex = 0;
            LanguageComboBox.SelectedIndex = 0;
            YearComboBox.SelectedIndex = 0;
            LoadStatistics();
        }
    }

    public class StatisticItem
    {
        public string Period { get; set; }
        public int Count { get; set; }
        public int MaxCount { get; set; }
    }
}