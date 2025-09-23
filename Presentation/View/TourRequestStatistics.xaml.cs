using BookingApp.Model;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourRequestStatistics.xaml
    /// </summary>
    public partial class TourRequestStatistics : Page
    {
        private TourRequestsStatisticsVM _viewModel;
        private bool _isLocationFilter = true;

        // Constructor with CSV option
        public TourRequestStatistics(User loggedInUser, bool useCsvData = false, string csvFilePath = null)
        {
            InitializeComponent();

            try
            {
                // Initialize ViewModel with CSV option
                _viewModel = new TourRequestsStatisticsVM(loggedInUser, useCsvData, csvFilePath);
                DataContext = _viewModel;

                // Debug: Check if data was loaded
                System.Diagnostics.Debug.WriteLine($"Using CSV data: {useCsvData}");
                System.Diagnostics.Debug.WriteLine($"CSV file path: {csvFilePath ?? "Using sample data"}");
                System.Diagnostics.Debug.WriteLine($"Locations count: {_viewModel.LocationRequestCounts?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Languages count: {_viewModel.LanguageRequestCounts?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Years count: {_viewModel.Years?.Count ?? 0}");

                // Initialize the years with "All Years" option
                InitializeYearSelection();

                // Set initial filter to location
                UpdateFilterControls();

                // Wait for UI to load, then initialize selections
                this.Loaded += (s, e) =>
                {
                    InitializeSelections();
                    UpdateStatistics();
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing statistics: {ex.Message}", "Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);

                // Fallback to regular constructor if CSV loading fails
                try
                {
                    _viewModel = new TourRequestsStatisticsVM(loggedInUser, false, null);
                    DataContext = _viewModel;
                    InitializeYearSelection();
                    UpdateFilterControls();
                    this.Loaded += (s, e) =>
                    {
                        InitializeSelections();
                        UpdateStatistics();
                    };
                }
                catch (Exception fallbackEx)
                {
                    MessageBox.Show($"Critical error: Could not initialize statistics view. {fallbackEx.Message}",
                        "Critical Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Original constructor for backward compatibility
        public TourRequestStatistics(User loggedInUser) : this(loggedInUser, false, null)
        {
        }

        // EXISTING METHOD - OpenTutorials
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

        // NEW METHODS FOR CSV LOADING
        
        /// <summary>
        /// Opens CSV statistics with your specific file path
        /// </summary>
        /// <param name="loggedInUser">The current logged in user</param>
        public static void OpenCsvStatistics(User loggedInUser)
        {
            try
            {
                // Your absolute path to the CSV file
                string csvFilePath = @"C:\Users\Marko\Desktop\Projekat\sims-in-2025-group-1-team-c\Resources\Data\tour-requests.csv";
                
                // Verify file exists before proceeding
                if (!File.Exists(csvFilePath))
                {
                    MessageBox.Show($"CSV file not found at: {csvFilePath}\nPlease check if the file exists at the specified location.", 
                                   "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Create the statistics page with CSV data
                var statisticsPage = new TourRequestStatistics(loggedInUser, true, csvFilePath);
                
                // Option 2: Opening in a new window
                var window = new Window
                {
                    Content = statisticsPage,
                    Title = "Tour Request Statistics - CSV Data",
                    Width = 1000,
                    Height = 800,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                window.Show();
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"CSV file not found: {ex.Message}\nPlease check if the file exists at the specified location.", 
                               "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading CSV statistics: {ex.Message}", "Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Alternative method that navigates instead of opening new window
        /// </summary>
        /// <param name="loggedInUser">The current logged in user</param>
        /// <param name="navigationService">Navigation service for page navigation</param>
        public static void NavigateToCsvStatistics(User loggedInUser, NavigationService navigationService)
        {
            try
            {
                string csvFilePath = @"C:\Users\Marko\Desktop\Projekat\sims-in-2025-group-1-team-c\Resources\Data\tour-requests.csv";
                
                if (!File.Exists(csvFilePath))
                {
                    MessageBox.Show($"CSV file not found at: {csvFilePath}", "File Missing", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var statisticsPage = new TourRequestStatistics(loggedInUser, true, csvFilePath);
                navigationService.Navigate(statisticsPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load CSV statistics: {ex.Message}", "Error", 
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Button click handler example for CSV loading
        /// Call this from a button click event
        /// </summary>
        public static void LoadCsvStatistics_Click(object sender, RoutedEventArgs e, User currentUser)
        {
            OpenCsvStatistics(currentUser);
        }

        // EXISTING METHODS (unchanged)

        private void InitializeYearSelection()
        {
            try
            {
                var years = new List<string> { "All Years" };
                if (_viewModel.Years != null && _viewModel.Years.Count > 0)
                {
                    years.AddRange(_viewModel.Years.Distinct().OrderBy(y => y));
                }

                YearComboBox.ItemsSource = years;
                YearComboBox.SelectedIndex = 0; // Select "All Years" by default

                System.Diagnostics.Debug.WriteLine($"Years initialized: {string.Join(", ", years)}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing years: {ex.Message}");
            }
        }

        private void InitializeSelections()
        {
            try
            {
                // Initialize with first location if available
                if (LocationComboBox.Items.Count > 0)
                {
                    LocationComboBox.SelectedIndex = 0;
                    System.Diagnostics.Debug.WriteLine($"Selected location: {LocationComboBox.SelectedItem}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("No locations available");
                }

                // Initialize with first language if available  
                if (LanguageComboBox.Items.Count > 0)
                {
                    LanguageComboBox.SelectedIndex = 0;
                    System.Diagnostics.Debug.WriteLine($"Selected language: {LanguageComboBox.SelectedItem}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("No languages available");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing selections: {ex.Message}");
            }
        }

        private void FilterType_Changed(object sender, RoutedEventArgs e)
        {
            try
            {
                if (LocationRadio?.IsChecked == true)
                {
                    _isLocationFilter = true;
                    LocationComboBox.IsEnabled = true;
                    LanguageComboBox.IsEnabled = false;

                    // Select first location if none selected
                    if (LocationComboBox.SelectedItem == null && LocationComboBox.Items.Count > 0)
                        LocationComboBox.SelectedIndex = 0;
                }
                else if (LanguageRadio?.IsChecked == true)
                {
                    _isLocationFilter = false;
                    LocationComboBox.IsEnabled = false;
                    LanguageComboBox.IsEnabled = true;

                    // Select first language if none selected
                    if (LanguageComboBox.SelectedItem == null && LanguageComboBox.Items.Count > 0)
                        LanguageComboBox.SelectedIndex = 0;
                }

                UpdateFilterControls();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in FilterType_Changed: {ex.Message}");
            }
        }

        private void LocationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLocationFilter && LocationComboBox.SelectedItem != null && _viewModel != null)
            {
                System.Diagnostics.Debug.WriteLine($"Location changed to: {LocationComboBox.SelectedItem}");
                UpdateStatistics();
            }
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLocationFilter && LanguageComboBox.SelectedItem != null && _viewModel != null)
            {
                System.Diagnostics.Debug.WriteLine($"Language changed to: {LanguageComboBox.SelectedItem}");
                UpdateStatistics();
            }
        }

        private void YearComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel != null && YearComboBox.SelectedItem != null)
            {
                System.Diagnostics.Debug.WriteLine($"Year changed to: {YearComboBox.SelectedItem}");
                UpdateStatistics();
            }
        }

        private void UpdateFilterControls()
        {
            // Update UI based on filter type
            if (_isLocationFilter)
            {
                LocationComboBox.IsEnabled = true;
                LanguageComboBox.IsEnabled = false;
            }
            else
            {
                LocationComboBox.IsEnabled = false;
                LanguageComboBox.IsEnabled = true;
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                if (_viewModel == null || YearComboBox.SelectedItem == null)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Cannot update statistics - missing viewmodel or year selection");
                    return;
                }

                string selectedYear = YearComboBox.SelectedItem?.ToString();
                bool isAllYears = selectedYear == "All Years";

                // Update filter display
                string filterValue = "";
                if (_isLocationFilter && LocationComboBox.SelectedItem != null)
                {
                    filterValue = LocationComboBox.SelectedItem.ToString();
                }
                else if (!_isLocationFilter && LanguageComboBox.SelectedItem != null)
                {
                    filterValue = LanguageComboBox.SelectedItem.ToString();
                }

                if (string.IsNullOrEmpty(filterValue))
                {
                    System.Diagnostics.Debug.WriteLine("No filter value selected");
                    return;
                }

                System.Diagnostics.Debug.WriteLine(
                    $"Updating statistics for {filterValue}, year: {selectedYear}, isAllYears: {isAllYears}");

                FilterDisplay.Text = $"{(_isLocationFilter ? "Location" : "Language")}: {filterValue}";
                TimeDisplay.Text = isAllYears ? "All Years (Yearly View)" : $"{selectedYear} (Monthly View)";

                // Get and display statistics
                var (statisticsData, totalCount) = GetStatisticsData(filterValue, selectedYear, isAllYears);

                RequestCountDisplay.Text = totalCount.ToString();

                System.Diagnostics.Debug.WriteLine(
                    $"Statistics data count: {statisticsData.Count}, Total: {totalCount}");

                // Update table
                UpdateStatisticsTable(statisticsData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating statistics: {ex.Message}");
                MessageBox.Show($"Error updating statistics: {ex.Message}", "Error", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private (ObservableCollection<StatisticItem> data, int totalCount) GetStatisticsData(string filterValue,
            string selectedYear, bool isAllYears)
        {
            try
            {
                if (string.IsNullOrEmpty(filterValue))
                    return (new ObservableCollection<StatisticItem>(), 0);

                Dictionary<string, int> rawData;

                if (isAllYears)
                {
                    // Get yearly data for the selected location/language
                    rawData = GetYearlyDataForFilter(filterValue);
                }
                else
                {
                    // Get monthly data for the selected year and location/language
                    rawData = GetMonthlyDataForFilter(filterValue, selectedYear);
                }

                var totalRequests = rawData.Values.Sum();
                var statisticsData = new ObservableCollection<StatisticItem>();

                foreach (var item in rawData.OrderBy(kvp => kvp.Key))
                {
                    var percentage = totalRequests > 0 ? (double)item.Value / totalRequests * 100 : 0;
                    statisticsData.Add(new StatisticItem
                    {
                        Period = item.Key,
                        Count = item.Value,
                        Percentage = Math.Round(percentage, 1)
                    });
                }

                return (statisticsData, totalRequests);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting statistics data: {ex.Message}");
                return (new ObservableCollection<StatisticItem>(), 0);
            }
        }

        private Dictionary<string, int> GetYearlyDataForFilter(string filterValue)
        {
            try
            {
                if (_isLocationFilter)
                {
                    var result = _viewModel.GetYearlyRequestCountsByLocation(filterValue);
                    System.Diagnostics.Debug.WriteLine(
                        $"Yearly data for location {filterValue}: {string.Join(", ", result.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
                    return result;
                }
                else
                {
                    var languageKey =
                        _viewModel.LanguageRequestCounts.Keys.FirstOrDefault(k => k.ToString() == filterValue);
                    if (languageKey != null)
                    {
                        var result = _viewModel.GetYearlyRequestCountsByLanguage(languageKey);
                        System.Diagnostics.Debug.WriteLine(
                            $"Yearly data for language {filterValue}: {string.Join(", ", result.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
                        return result;
                    }

                    return new Dictionary<string, int>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting yearly data: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }

        private Dictionary<string, int> GetMonthlyDataForFilter(string filterValue, string year)
        {
            try
            {
                if (_isLocationFilter)
                {
                    var result = _viewModel.GetMonthlyRequestCountsByLocation(filterValue, year);
                    System.Diagnostics.Debug.WriteLine(
                        $"Monthly data for location {filterValue}, year {year}: {string.Join(", ", result.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
                    return result;
                }
                else
                {
                    var languageKey =
                        _viewModel.LanguageRequestCounts.Keys.FirstOrDefault(k => k.ToString() == filterValue);
                    if (languageKey != null)
                    {
                        var result = _viewModel.GetMonthlyRequestCountsByLanguage(languageKey, year);
                        System.Diagnostics.Debug.WriteLine(
                            $"Monthly data for language {filterValue}, year {year}: {string.Join(", ", result.Select(kvp => $"{kvp.Key}:{kvp.Value}"))}");
                        return result;
                    }

                    return new Dictionary<string, int>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting monthly data: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }

        private void UpdateStatisticsTable(ObservableCollection<StatisticItem> data)
        {
            try
            {
                if (data != null && data.Count > 0)
                {
                    StatisticsDataGrid.ItemsSource = data;
                    StatisticsDataGrid.Visibility = Visibility.Visible;
                    NoDataMessage.Visibility = Visibility.Collapsed;
                }
                else
                {
                    StatisticsDataGrid.Visibility = Visibility.Collapsed;
                    NoDataMessage.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating statistics table: {ex.Message}");
            }
        }
    }

    // Helper class for statistics display
    public class StatisticItem
    {
        public string Period { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}