using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using BookingApp.Model;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class AddAccommodationPage : Window
    {
        private AccommodationService _accommodationService;
        public User LoggedInUser { get; set; }

        // Lista za putanje slika
        private List<string> ImagePaths = new List<string>();
        private ObservableCollection<Accommodation> MyAccommodations;
        public AddAccommodationPage(User user, ObservableCollection<Accommodation> myAccommodations, string cityCountry = null)
        {
            InitializeComponent();
            _accommodationService = new AccommodationService();
            LoggedInUser = user;
            MyAccommodations = myAccommodations;

            // default vrednosti
            MaxGuestsNumberTextBox.Text = "1";
            MinReservationDaysTextBox.Text = "1";
            CancellationDaysNumberTextBox.Text = "1";
            
            if (!string.IsNullOrEmpty(cityCountry))
            {
                // Pretpostavljamo format "City, Country"
                var parts = cityCountry.Split(", ");
                if (parts.Length == 2)
                {
                    CityTextBox.Text = parts[0];
                    CountryTextBox.Text = parts[1];
                }
            }
        }

        private void BrowseImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };
            if (dlg.ShowDialog() == true)
            {
                foreach (var file in dlg.FileNames)
                {
                    if (!ImagePaths.Contains(file))
                        ImagePaths.Add(file);
                }

                // update preview
                ImagesPreview.ItemsSource = null;
                ImagesPreview.ItemsSource = ImagePaths;
            }
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string path)
            {
                ImagePaths.Remove(path);

                // update preview
                ImagesPreview.ItemsSource = null;
                ImagesPreview.ItemsSource = ImagePaths;
            }
        }

        private void AddAccommodation(object sender, RoutedEventArgs e)
        {
            if (!AreFieldsValid()) return;

            // Parsiranje numeričkih polja
            if (!int.TryParse(MaxGuestsNumberTextBox.Text, out int maxGuests) ||
                !int.TryParse(MinReservationDaysTextBox.Text, out int minDays) ||
                !int.TryParse(CancellationDaysNumberTextBox.Text, out int cancelDays))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            // Validacija tipa smeštaja
            if (TypeComboBox.SelectedItem is not ComboBoxItem selectedItem ||
                !Enum.TryParse(selectedItem.Content.ToString(), out Accommodation.AccommodationType type))
            {
                MessageBox.Show("Please select a valid type.");
                return;
            }

            // Poziv helper metode koja kreira i dodaje smeštaj
            CreateAndAddAccommodation(maxGuests, minDays, cancelDays, type);
        }

        private void CreateAndAddAccommodation(int maxGuests, int minDays, int cancelDays, Accommodation.AccommodationType type)
        {
            var newAccommodation = new Accommodation
            {
                Id = _accommodationService.GetNextId(),
                Name = NameTextBox.Text.Trim(),
                OwnerId = LoggedInUser.Id,
                City = CityTextBox.Text.Trim(),
                Country = CountryTextBox.Text.Trim(),
                Type = type,
                MaxGuestsNumber = maxGuests,
                MinReservationDays = minDays,
                CancellationDaysNumber = cancelDays,
                ImagePaths = new List<string>(ImagePaths)
            };

            _accommodationService.AddAccommodation(newAccommodation);
            MyAccommodations.Add(newAccommodation);

            MessageBox.Show("Accommodation successfully added!");
            Close();
        }

        private bool AreFieldsValid()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(CityTextBox.Text) ||
                string.IsNullOrWhiteSpace(CountryTextBox.Text) ||
                string.IsNullOrWhiteSpace(TypeComboBox.Text) ||
                string.IsNullOrWhiteSpace(MaxGuestsNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(MinReservationDaysTextBox.Text) ||
                string.IsNullOrWhiteSpace(CancellationDaysNumberTextBox.Text) ||
                ImagePaths.Count == 0)
            {
                MessageBox.Show("All fields are required, and at least one image must be uploaded!");
                return false;
            }
            return true;
        }

        // Increment / Decrement dugmad
        private void AdjustTextBox(TextBox tb, int delta)
        {
            if (int.TryParse(tb.Text, out int val))
            {
                val += delta;
                if (val < 1) val = 1;
                tb.Text = val.ToString();
            }
        }

        private void IncreaseMaxGuests_Click(object sender, RoutedEventArgs e) => AdjustTextBox(MaxGuestsNumberTextBox, 1);
        private void DecreaseMaxGuests_Click(object sender, RoutedEventArgs e) => AdjustTextBox(MaxGuestsNumberTextBox, -1);

        private void IncreaseMinDays_Click(object sender, RoutedEventArgs e) => AdjustTextBox(MinReservationDaysTextBox, 1);
        private void DecreaseMinDays_Click(object sender, RoutedEventArgs e) => AdjustTextBox(MinReservationDaysTextBox, -1);

        private void IncreaseCancelDays_Click(object sender, RoutedEventArgs e) => AdjustTextBox(CancellationDaysNumberTextBox, 1);
        private void DecreaseCancelDays_Click(object sender, RoutedEventArgs e) => AdjustTextBox(CancellationDaysNumberTextBox, -1);
    }
}
