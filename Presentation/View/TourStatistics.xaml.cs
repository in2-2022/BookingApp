using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using BookingApp.Model;
using BookingApp.ViewModels;
using BookingApp.Services;
using Microsoft.Win32;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourStatistics.xaml
    /// </summary>
    public partial class TourStatistics : Page
    {
        private TourStatisticsViewModel _viewModel;
        private TourReportService _reportService;
        private TourTracking _currentSelectedTour;

        public TourStatistics()
        {
            InitializeComponent();
            _viewModel = new TourStatisticsViewModel();
            _reportService = new TourReportService();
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
                _currentSelectedTour = selectedTour;
                
                // Calculate age group statistics for selected tour
                _viewModel.ChooseTour(selectedTour);
                UpdateStatisticsDisplay();
                
                // Enable PDF generation button
                GeneratePdfButton.IsEnabled = true;
            }
            else
            {
                _currentSelectedTour = null;
                ClearStatistics();
                
                // Disable PDF generation button
                GeneratePdfButton.IsEnabled = false;
            }
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSelectedTour == null)
            {
                MessageBox.Show("Please select a tour first.", "No Tour Selected", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Show save dialog
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    DefaultExt = "pdf",
                    FileName = $"Tour_Report_{_currentSelectedTour.TourId}_{_currentSelectedTour.StartDateTime:yyyy-MM-dd_HH-mm}.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Generate PDF report
                    _reportService.GenerateTourReport(_currentSelectedTour, saveFileDialog.FileName);
                    
                    // Show success message with option to open the file
                    var result = MessageBox.Show(
                        $"PDF report generated successfully!\n\nFile saved to: {saveFileDialog.FileName}\n\nWould you like to open the file now?",
                        "PDF Generated", 
                        MessageBoxButton.YesNo, 
                        MessageBoxImage.Information);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveFileDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Unable to open PDF file: {openEx.Message}",
                                "Error Opening File", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF report: {ex.Message}", 
                    "PDF Generation Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
            
            // Reset current selected tour
            _currentSelectedTour = null;
            
            // Disable PDF button
            if (GeneratePdfButton != null)
                GeneratePdfButton.IsEnabled = false;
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