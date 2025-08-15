using BookingApp.Model;
using BookingApp.Repository;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class MyAccommodationsPage : Page
    {
        private AccommodationService _accommodationService;

        public User LoggedInUser { get; set; }
        
        public MyAccommodationsPage(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            _accommodationService = new AccommodationService();
            LoadAccommodations();
        }

        private void LoadAccommodations()
        {
            List<Accommodation> accommodations = _accommodationService
                .GetAll()
                .FindAll(a => a.OwnerId == LoggedInUser.Id);

            foreach (Accommodation acc in accommodations)
            {
                var border = new Border
                {
                    BorderBrush = System.Windows.Media.Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(10)
                };

                var panel = new StackPanel { Orientation = Orientation.Vertical };

                panel.Children.Add(new TextBlock
                {
                    Text = $"Name: {acc.Name}",
                    FontWeight = FontWeights.Bold,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 4)
                });

                panel.Children.Add(new TextBlock { Text = $"Location: {acc.City}, {acc.Country}" });
                panel.Children.Add(new TextBlock { Text = $"Type: {acc.Type}" });
                panel.Children.Add(new TextBlock { Text = $"Max Guests: {acc.MaxGuestsNumber}" });
                panel.Children.Add(new TextBlock { Text = $"Min Reservation Days: {acc.MinReservationDays}" });

                // Dodavanje slike ako postoji makar jedna
                if (acc.ImagePaths != null && acc.ImagePaths.Count > 0)
                {
                    string imagePath = acc.ImagePaths[0];

                    try
                    {
                        var image = new Image
                        {
                            Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(imagePath, System.UriKind.RelativeOrAbsolute)),
                            Width = 200,
                            Height = 150,
                            Margin = new Thickness(0, 10, 0, 0),
                            Stretch = System.Windows.Media.Stretch.UniformToFill
                        };

                        panel.Children.Add(image);
                    }
                    catch
                    {
                        panel.Children.Add(new TextBlock
                        {
                            Text = $"(Image failed to load: {imagePath})",
                            Foreground = System.Windows.Media.Brushes.Red,
                            FontStyle = FontStyles.Italic,
                            Margin = new Thickness(0, 10, 0, 0)
                        });
                    }
                }

                // Dugme za ocenjivanje gosta
                var rateGuestButton = new Button
                {
                    Content = "Rate Guest",
                    Width = 120,
                    Margin = new Thickness(0, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left
                };

                rateGuestButton.Click += (sender, e) =>
                {
                    // Ovde treba da proslediš prave ID-jeve, za primer koristim fiksne vrednosti
                    int guestId = 1; // Ovde treba logika da se uzme guestId, npr. iz rezervacije ili konteksta
                    int ownerId = LoggedInUser.Id;
                    int accommodationId = acc.Id;

                    var rateWindow = new GuestRatingWindow(guestId, ownerId, accommodationId);
                    rateWindow.ShowDialog();
                };

                panel.Children.Add(rateGuestButton);

                border.Child = panel;
                AccommodationsPanel.Children.Add(border);
            }
        }

    }
}
