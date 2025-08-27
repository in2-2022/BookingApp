using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class CreateTourRequestPage : Page
{
    private readonly TourRequestService _service;
        private readonly int _touristId;

        public CreateTourRequestPage(int touristId)
        {
            InitializeComponent();
            _service = new TourRequestService();
            _touristId = touristId;
        }

        private void CreateRequest_Click(object sender, RoutedEventArgs e)
        {
            // 1️⃣ Validacija unosa
            if (string.IsNullOrWhiteSpace(CityTextBox.Text) ||
                string.IsNullOrWhiteSpace(CountryTextBox.Text) ||
                string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ||
                string.IsNullOrWhiteSpace(LanguageTextBox.Text) ||
                string.IsNullOrWhiteSpace(PeopleCountTextBox.Text) ||
                string.IsNullOrWhiteSpace(PeopleInfoTextBox.Text) ||
                !StartDatePicker.SelectedDate.HasValue ||
                !EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(PeopleCountTextBox.Text, out int peopleCount) || peopleCount <= 0)
            {
                MessageBox.Show("Number of people must be a positive integer.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (endDate < startDate)
            {
                MessageBox.Show("End date must be after start date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2️⃣ Kreiranje novog TourRequest objekta
            var newRequest = new TourRequest
            {
                TouristId = _touristId,
                City = CityTextBox.Text.Trim(),
                Country = CountryTextBox.Text.Trim(),
                Description = DescriptionTextBox.Text.Trim(),
                Language = LanguageTextBox.Text.Trim(),
                PeopleCount = peopleCount,
                PeopleInfo = PeopleInfoTextBox.Text.Trim(),
                StartDate = startDate,
                EndDate = endDate,
                Status = TourRequestStatus.OnHold
            };

            try
            {
                // 3️⃣ Čuvanje preko servisa
                _service.Create(newRequest);

                MessageBox.Show("Tour request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // 4️⃣ Povratak na MyRequestsPage
                NavigationService?.Navigate(new MyRequestsPage(_touristId));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tour request: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    
}