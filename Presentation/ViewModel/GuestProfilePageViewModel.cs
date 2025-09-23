using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Diagnostics;
using System.IO;
using System.Linq;
using iTextSharp.text;
using MessageBox = System.Windows.MessageBox;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestProfilePageViewModel : BaseViewModel
    {
        private readonly GuestRatingService _guestRatingService = new GuestRatingService();
        private readonly User _loggedInUser;

        public GuestProfilePageViewModel(User loggedInUser)
        {
            _loggedInUser = loggedInUser;

            Username = _loggedInUser.Username;

            Reviews = new ObservableCollection<GuestRatingDto>(_guestRatingService.GetRatingsForProfile(_loggedInUser.Id).OrderByDescending(r => r.CreationTime));

            LogoutCommand = new RelayCommand(_ => OnLogout?.Invoke());
            GenerateReportCommand = new RelayCommand(GenerateReport);
        }

        public ObservableCollection<GuestRatingDto> Reviews { get; }

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public ICommand LogoutCommand { get; }
        public ICommand GenerateReportCommand { get; }

        // Ovo je action koji ce Page postaviti za stvarnu navigaciju
        public Action OnLogout { get; set; }
     
        private void GenerateReport(object parameter)
        {
            // Kreiraj dokument
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Guest Rating Report";

            //  Dodaj stranicu
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            // Fontovi
            XFont titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont textFont = new XFont("Arial", 12, XFontStyleEx.Regular);
            XFont smallFont = new XFont("Arial", 10, XFontStyleEx.Italic);

            double y = 40;

            // ljubicasti baner
            gfx.DrawRectangle(XBrushes.MediumPurple, new XRect(0, 0, page.Width, 60));

            // Naslov
            gfx.DrawString("Guest Rating Report", titleFont, XBrushes.White,
                new XRect(0, 15, page.Width, 30), XStringFormats.TopCenter);

            y = 80;

            // Datum generisanja
            string date = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            gfx.DrawString($"Generated on: {date}", smallFont, XBrushes.Black,
                new XRect(40, y, page.Width, 20), XStringFormats.TopLeft);
            y += 40;

            // Username
            gfx.DrawString($"Username: {_loggedInUser.Username}", textFont, XBrushes.Black,
                new XRect(40, y, page.Width, 20), XStringFormats.TopLeft);
            y += 30;

            // ocene
            var avgCleanliness = Reviews.Count > 0 ? Reviews.Average(r => r.Cleanliness) : 0;
            var avgAdherence = Reviews.Count > 0 ? Reviews.Average(r => r.AdherenceToRules) : 0;

            gfx.DrawString($"Average Cleanliness: {avgCleanliness:F2}/5", textFont, XBrushes.Black, new XPoint(40, y));
            y += 25;

            gfx.DrawString($"Average Adherence to Rules: {avgAdherence:F2}/5", textFont, XBrushes.Black, new XPoint(40, y));
            y += 40;

            // slika
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "ratingReport.png");

            if (File.Exists(imagePath))
            {
                XImage image = XImage.FromFile(imagePath);

                // smanji ako je slika prevelika
                double imgWidth = 150;
                double imgHeight = (image.PixelHeight * imgWidth) / image.PixelWidth;

                gfx.DrawImage(image, 40, y, imgWidth, imgHeight);
                y += imgHeight + 20;
            }

           SaveFileDialog dialog = new SaveFileDialog
           {
               FileName = "GuestReport.pdf",
               Filter = "PDF Files (*.pdf)|*.pdf",
               Title = "Save Guest Report",
               InitialDirectory = Path.Combine(
                   Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                   "Downloads")
           };

           if (dialog.ShowDialog() == true)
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
}