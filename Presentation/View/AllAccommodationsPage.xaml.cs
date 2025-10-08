using System.Collections.ObjectModel;
using System.IO;
using BookingApp.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Repository;

//using System.Collections.ObjectModel;

namespace BookingApp.Presentation.View
{
    public partial class MyAccommodationsPage : Page
    {
        private AccommodationService _accommodationService;
        public User LoggedInUser { get; set; }
        public ObservableCollection<Accommodation> MyAccommodations { get; set; }

        public MyAccommodationsPage(User user)
        {
            InitializeComponent();
            _accommodationService = new AccommodationService();
            LoggedInUser = user;
            LoadData();
        }

        private void LoadData()
        {
            var myAccommodations = _accommodationService
                .GetAll()
                .FindAll(a => a.OwnerId == LoggedInUser.Id && a.IsDeleted == false);

            MyAccommodations = new ObservableCollection<Accommodation>(myAccommodations);
            AccommodationsList.ItemsSource = MyAccommodations;
        }

        private void AddAccommodation_Click(object sender, RoutedEventArgs e)
        {
            // Otvaramo AddAccommodationPage u modalnom prozoru
            var addWindow = new AddAccommodationPage(LoggedInUser, MyAccommodations);
            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void ViewAccommodation_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Accommodation selectedAccommodation)
            {
                var detailsWindow = new AccommodationDetailsWindow(selectedAccommodation, MyAccommodations);
                detailsWindow.Owner = Window.GetWindow(this); // Postavi parent window
                detailsWindow.ShowDialog(); // Modalni popup
                LoadData();
            }
        }
        
        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var reportService = new OwnerReportService(
                    new OwnerRatingRepository(),
                    new AccommodationRepository()
                );

                // Generiši DTO listu
                var reportData = reportService.GenerateReport(LoggedInUser.Id);

                // Generiši PDF
                var pdfBytes = reportService.GeneratePdfReport(reportData);

                // Sačuvaj u temp file
                string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "OwnerReport.pdf");
                System.IO.File.WriteAllBytes(tempPath, pdfBytes);

                // Prikaži u PDF viewer-u unutar aplikacije
                var viewerWindow = new Window
                {
                    Title = "Owner Report",
                    Width = 800,
                    Height = 600
                };

                var browser = new WebBrowser();
                browser.Navigate(tempPath);
                viewerWindow.Content = browser;
                viewerWindow.ShowDialog();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}");
            }
        }

        private void Page_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl + R → otvori report
            if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
            {
                GenerateReport_Click(sender, e);
                e.Handled = true;
            }
            
        }

    }
}