using BookingApp.Model;
using BookingApp.Repository;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class AllAccommodationsPage : Page
    {
        private AccommodationService _accommodationService;

        public AllAccommodationsPage()
        {
            InitializeComponent();
            _accommodationService = new AccommodationService();
            LoadAccommodations();
        }

        private void LoadAccommodations()
{
    List<Accommodation> accommodations = _accommodationService.GetAll();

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

        border.Child = panel;
        AccommodationsPanel.Children.Add(border);
    }
}

    }
}