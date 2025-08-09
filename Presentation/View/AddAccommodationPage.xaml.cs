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
        private readonly AccommodationRepository _repository;
        private AccommodationService _accommodationService;

        public AddAccommodationPage()
        {
            InitializeComponent();
            _repository = new AccommodationRepository();
        }

        private void AddAccommodation(object sender, RoutedEventArgs e)
        {
            // Provera da su sva polja popunjena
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
                return;
            }

            // Validacija da su numeričke vrednosti validne
            if (!int.TryParse(MaxGuestsNumberTextBox.Text, out int maxGuests) ||
                !int.TryParse(MinReservationDaysTextBox.Text, out int minDays) ||
                !int.TryParse(CancellationDaysNumberTextBox.Text, out int cancellationDays))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            // Konverzija tipa
            if (!Enum.TryParse(TypeComboBox.Text, out Accommodation.AccommodationType type))
            {
                MessageBox.Show("Invalid accommodation type. Use: Apartment, House, or Cottage.");
                return;
            }

            // Kreiranje instance
            var newAccommodation = new Accommodation
            {
                Id = _accommodationService.NextId(),
                Name = NameTextBox.Text,
                OwnerId = 1, // ili pokupi iz logovanog korisnika ako postoji logika
                Country = "", // ako koristiš city i country odvojeno
                City = CountryTextBox.Text,
                Type = type,
                MaxGuestsNumber = maxGuests,
                MinReservationDays = minDays,
                ImagePaths = new List<string> { ImagePathTextBox.Text.Trim() }
            };

            // Dodaj u repozitorijum
            _accommodationService.AddAccommodation(newAccommodation);
            

            // Očisti forme
            NameTextBox.Clear();
            CityTextBox.Clear();
            CountryTextBox.Clear();
            //TypeComboBox.ClearValue();
            MaxGuestsNumberTextBox.Clear();
            MinReservationDaysTextBox.Clear();
            CancellationDaysNumberTextBox.Clear();
            ImagePathTextBox.Clear();

            MessageBox.Show("Accommodation successfully added!");
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
