using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using BookingApp.Model;
using BookingApp.ViewModels;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourStatistics.xaml
    /// </summary>
    public partial class TourStatistics : Page
    {
        private TourStatisticsViewModel _viewModel;

        public TourStatistics()
        {
            InitializeComponent();
            _viewModel = new TourStatisticsViewModel();
            DataContext = _viewModel;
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
        private void ShowAllTimeButton_Click(object sender, RoutedEventArgs e)
        {
            // Clear year selection to show all-time statistics
            YearComboBox.SelectedItem = null;
            
            // Use the ViewModel method to reset to all-time statistics
            _viewModel.ResetToAllTime();
            
            // Clear any selected tour statistics
            ClearStatistics();
        }

        private void ToursDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ToursDataGrid.SelectedItem is TourTracking selectedTour)
            {
                // Calculate age group statistics for selected tour
                _viewModel.ChooseTour(selectedTour);
                UpdateStatisticsDisplay();
            }
            else
            {
                ClearStatistics();
            }
        }

        private void UpdateStatisticsDisplay()
        {
            if (_viewModel.SelectedTourStatistics != null && _viewModel.SelectedTourStatistics.Length >= 3)
            {
                // Update the display with age group counts
                Under18Count.Text = _viewModel.SelectedTourStatistics[0].ToString();
                Adult18To50Count.Text = _viewModel.SelectedTourStatistics[1].ToString();
                Over50Count.Text = _viewModel.SelectedTourStatistics[2].ToString();
                
                // Show the statistics panel and hide the prompt
                StatisticsPanel.Visibility = Visibility.Visible;
                StatisticsPrompt.Visibility = Visibility.Collapsed;
            }
            else
            {
                ClearStatistics();
            }
        }

        private void ClearStatistics()
        {
            // Hide statistics panel and show prompt
            StatisticsPanel.Visibility = Visibility.Collapsed;
            StatisticsPrompt.Visibility = Visibility.Visible;
            
            // Clear the data grid selection
            ToursDataGrid.SelectedItem = null;
            
            // Reset statistics counts
            Under18Count.Text = "0";
            Adult18To50Count.Text = "0";
            Over50Count.Text = "0";
        }
        
    }

    /// <summary>
    /// Converter to calculate tour utilization percentage
    /// </summary>
    public class UtilizationConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && 
                values[0] is int visitorCount && 
                values[1] is int maxCapacity && 
                maxCapacity > 0)
            {
                return (double)visitorCount / maxCapacity * 100;
            }
            return 0.0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}