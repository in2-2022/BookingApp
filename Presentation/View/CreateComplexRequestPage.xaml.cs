using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Presentation.View
{
    public partial class CreateComplexRequestPage : Page
    {
        private readonly int _touristId;
        private int _partsCount;
        private readonly List<TourRequest> _partsRequests;

        public CreateComplexRequestPage(int touristId)
        {
            InitializeComponent();
            _touristId = touristId;
            _partsRequests = new List<TourRequest>();
        }

        private void EnterPartsCount_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PartsCountTextBox.Text, out _partsCount) || _partsCount <= 0)
            {
                MessageBox.Show("Please enter a valid number greater than 0.");
                return;
            }

            PartsContainer.Children.Clear();
            _partsRequests.Clear();

            for (int i = 1; i <= _partsCount; i++)
            {
                StackPanel partPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                
                TextBlock label = new TextBlock
                {
                    Text = $"Part {i}:",
                    Width = 100,
                    VerticalAlignment = VerticalAlignment.Center
                };

                Button addButton = new Button
                {
                    Content = "+",
                    Tag = i - 1,
                    Width = 30,
                    Height = 30
                };

                addButton.Click += AddPart_Click;

                partPanel.Children.Add(label);
                partPanel.Children.Add(addButton);

                PartsContainer.Children.Add(partPanel);

                // Dodavanje prazne instance za svaki deo
                _partsRequests.Add(new TourRequest { TouristId = _touristId });
            }
        }

        private void AddPart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int index)
            {
                // Otvaramo CreateTourRequestPage za taj deo
                var tourRequestPage = new CreateTourRequestPage(_touristId, _partsRequests[index]);
                NavigationService?.Navigate(tourRequestPage);
            }
        }

        private void FinishComplexRequest_Click(object sender, RoutedEventArgs e)
        {
            // Provera da li su svi delovi popunjeni
            var incompletePart = _partsRequests.FirstOrDefault(r =>
                string.IsNullOrWhiteSpace(r.City) ||
                string.IsNullOrWhiteSpace(r.Country) ||
                string.IsNullOrWhiteSpace(r.Description) ||
                string.IsNullOrWhiteSpace(r.Language) ||
                r.PeopleCount <= 0 ||
                string.IsNullOrWhiteSpace(r.PeopleInfo) ||
                r.StartDate == DateTime.MinValue ||
                r.EndDate == DateTime.MinValue
            );

            if (incompletePart != null)
            {
                MessageBox.Show("Please fill in all fields for all parts before finishing the complex request.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kreiranje kompleksnog zahteva
            var complexRequest = new BookingApp.Domain.Model.ComplexTourRequest
            {
                TouristId = _touristId,
                PartsCount = _partsCount,
                Status = "OnHold",
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            var repository = new ComplexTourRequestRepository();
            repository.Add(complexRequest);

            MessageBox.Show("Complex tour request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            // Vraćanje na listu složenih zahteva
            NavigationService?.Navigate(new ComplexRequestsPage(_touristId));
        }
    }
}
