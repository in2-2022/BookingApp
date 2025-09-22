using BookingApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Views
{
    public partial class LiveTour : UserControl
    {
        public LiveTour()
        {
            InitializeComponent();
            DataContext = new LiveTourViewModel();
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
}