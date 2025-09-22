using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using BookingApp.Model;
using BookingApp.Presentation.ViewModel;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using MessageBox = System.Windows.MessageBox;

namespace BookingApp.Presentation.View;
public partial class AllReservationsPage : Page
    {
        private readonly AllReservationsPageViewModel _viewModel;
        private readonly User _currentUser;

        public AllReservationsPage(int userId)
        {
            InitializeComponent();

            // Pretpostavljamo da imaš neku metodu za dohvat User objekta na osnovu userId
            _currentUser = GetUserById(userId);

            _viewModel = new AllReservationsPageViewModel(_currentUser);

            // --- NAVIGACIJA: Back ---
            _viewModel.NavigateBackAction = () =>
            {
                if (this.NavigationService?.CanGoBack == true)
                    this.NavigationService.GoBack();
            };

            // --- NAVIGACIJA NA TOURNOTIFICATIONSPAGE ---
            _viewModel.NavigateNotificationsAction = () =>
            {
                var notificationsPage = new TourNotificationPage();
                this.NavigationService?.Navigate(notificationsPage);
            };

            // --- NAVIGACIJA: Make Reservation ---
            _viewModel.NavigateMakeReservationAction = () =>
            {
                var makeReservationPage = new CreateTourRequestPage(_currentUser.Id);
                this.NavigationService?.Navigate(makeReservationPage);
            };

            // --- GENERISANJE IZVEŠTAJA (PDF) ---
            _viewModel.GenerateReportAction = () =>
            {
                MessageBox.Show("PDF report generated successfully!", "Report",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                    GenerateReport();
            };
            
            // --- NOVO: Navigacija na ActiveToursPage ---
            _viewModel.NavigateActiveToursAction = () =>
            {
                var activeToursPage = new ActiveToursPage(_currentUser);
                this.NavigationService?.Navigate(activeToursPage);
            };

            // --- BOTTOM NAVIGATION ---
            _viewModel.NavigateSearchAction = () =>
            {
                var searchPage = new TouristOverview(_currentUser);
                this.NavigationService?.Navigate(searchPage);
            };

            _viewModel.NavigateReservationsAction = () =>
            {
                // Sam si već na ovoj stranici, ali možeš ostaviti radi konzistentnosti
                var reservationsPage = new AllReservationsPage(_currentUser.Id);
                this.NavigationService?.Navigate(reservationsPage);
            };

            _viewModel.NavigateFeedbackAction = () =>
            {
                var completedPage = new CompletedToursPage(_currentUser);
                this.NavigationService?.Navigate(completedPage);
            };

            _viewModel.NavigateRequestsAction = () =>
            {
                var requestsPage = new MyRequestsPage(_currentUser.Id);
                this.NavigationService?.Navigate(requestsPage);
            };

            DataContext = _viewModel;
        }

        // Dummy metoda – prilagodi svojoj implementaciji
        private User GetUserById(int userId)
        {
            // Možeš dohvatiti korisnika iz baze, repozitorijuma ili memorije
            return new User { Id = userId, Username = "Tourist" };
        }
        
private void GenerateReport()
{
    // Kreiraj dokument
    PdfDocument document = new PdfDocument();
    document.Info.Title = "Tour Attendance Report";

    // Dodaj stranicu
    PdfPage page = document.AddPage();
    XGraphics gfx = XGraphics.FromPdfPage(page);

    // Fontovi
    XFont titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
    XFont textFont = new XFont("Arial", 12, XFontStyleEx.Regular);
    XFont smallFont = new XFont("Arial", 10, XFontStyleEx.Italic);

    double y = 40;

    // zeleni baner
    var customBrush = new XSolidBrush(XColor.FromArgb(0xA5, 0xD6, 0xA7));
    gfx.DrawRectangle(customBrush, new XRect(0, 0, page.Width, 60));

    // Naslov
    gfx.DrawString("Tour Attendance Report", titleFont, XBrushes.White,
        new XRect(0, 15, page.Width, 30), XStringFormats.TopCenter);

    y = 80;

    // Datum generisanja
    string date = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    gfx.DrawString($"Generated on: {date}", smallFont, XBrushes.Black,
        new XRect(40, y, page.Width, 20), XStringFormats.TopLeft);
    y += 40;

    // Username
    /*gfx.DrawString($"Username: {_currentUser.Username}", textFont, XBrushes.Black,
        new XRect(40, y, page.Width, 20), XStringFormats.TopLeft);
    y += 30;*/

    // Naslov za tabelu
    gfx.DrawString("Reservations:", textFont, XBrushes.Black, new XPoint(40, y));
    y += 25;

    // Iscrtavanje rezervacija (Name, City, Date)
    foreach (var reservation in _viewModel.TourReservations)
    {
        string line = $"{reservation.DateTime:dd.MM.yyyy} | {reservation.Name} | {reservation.City}, {reservation.Country} | {reservation.Language}";
        gfx.DrawString(line, smallFont, XBrushes.Black, new XRect(40, y, page.Width - 80, 20), XStringFormats.TopLeft);
        y += 20;

        // Ako dođemo do dna strane, dodaj novu
        if (y > page.Height - 60)
        {
            page = document.AddPage();
            gfx = XGraphics.FromPdfPage(page);
            y = 40;
        }
    }

    // Dijalog za čuvanje
    SaveFileDialog dialog = new SaveFileDialog
    {
        FileName = "TourAttendanceReport.pdf",
        Filter = "PDF Files (*.pdf)|*.pdf",
        Title = "Save Tour Report",
        InitialDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads")
    };

    if (dialog.ShowDialog() == DialogResult.OK)


    {
        document.Save(dialog.FileName);

        if (MessageBox.Show("Report saved successfully! Do you want to open it now?",
                "Report Saved", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
    }
}

        
        
    }

