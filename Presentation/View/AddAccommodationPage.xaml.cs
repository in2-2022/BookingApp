using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class AddAccommodationPage : Page
    {
        private AccommodationService _accommodationService;
        public User LoggedInUser { get; set; }

        public AddAccommodationPage(User user)
        {
            InitializeComponent();
            _accommodationService = new AccommodationService();
            LoggedInUser = user;
        }
        
        private void AddAccommodation(object sender, RoutedEventArgs e)
        {
            if (!AreFieldsValid())
                return;

            if (!TryParseInputs(out var inputs))
                return;

            if (!TryParseAccommodationType(out Accommodation.AccommodationType type))
                return;

            var newAccommodation = CreateAccommodation(inputs, type);
            _accommodationService.AddAccommodation(newAccommodation);

            ClearForm();
            MessageBox.Show("Accommodation successfully added!");
        }
        private bool AreFieldsValid()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(CountryTextBox.Text) ||
                string.IsNullOrWhiteSpace(CityTextBox.Text) ||
                string.IsNullOrWhiteSpace(TypeComboBox.Text) ||
                string.IsNullOrWhiteSpace(MaxGuestsNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(MinReservationDaysTextBox.Text) ||
                string.IsNullOrWhiteSpace(CancellationDaysNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(ImagePathTextBox.Text))
            {
                MessageBox.Show("All fields are required!");
                return false;
            }
            return true;
        }

        private record ParsedInputs(int MaxGuests, int MinDays, int CancellationDays);

        private bool TryParseInputs(out ParsedInputs result)
        {
            result = null;
            if (!int.TryParse(MaxGuestsNumberTextBox.Text, out int maxGuests) ||
                !int.TryParse(MinReservationDaysTextBox.Text, out int minDays) ||
                !int.TryParse(CancellationDaysNumberTextBox.Text, out int cancellationDays))
            {
                MessageBox.Show("Please enter valid numbers.");
                return false;
            }

            result = new ParsedInputs(maxGuests, minDays, cancellationDays);
            return true;
        }

        private bool TryParseAccommodationType(out Accommodation.AccommodationType type)
        {
            type = Accommodation.AccommodationType.Apartment; // default
            if (TypeComboBox.SelectedItem is ComboBoxItem selectedItem && Enum.TryParse(selectedItem.Content.ToString(), out type))
            {
                return true;
            }
            return false;
        }

        private Accommodation CreateAccommodation(ParsedInputs inputs, Accommodation.AccommodationType type)
        {
            return new Accommodation
            {
                Id = _accommodationService.GetNextId(),
                Name = NameTextBox.Text,
                OwnerId = LoggedInUser.Id,
                Country = CountryTextBox.Text,
                City = CityTextBox.Text,
                Type = type,
                MaxGuestsNumber = inputs.MaxGuests,
                MinReservationDays = inputs.MinDays,
                CancellationDaysNumber = inputs.CancellationDays,
                ImagePaths = new List<string> { ImagePathTextBox.Text.Trim() }
            };
        }

        private void ClearForm()
        {
            NameTextBox.Clear();
            CityTextBox.Clear();
            CountryTextBox.Clear();
            MaxGuestsNumberTextBox.Clear();
            MinReservationDaysTextBox.Clear();
            CancellationDaysNumberTextBox.Clear();
            ImagePathTextBox.Clear();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
