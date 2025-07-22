using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookingApp.Repository;
using BookingApp.Serializer;
using BookingApp.Services;

namespace BookingApp.Presentation.View
{
    public partial class BookingPage : Page
    {
        private readonly Accommodation _accommodation;
        private readonly User _guest;
        private readonly ReservationService _reservationService;
        private List<DateTime> _availableDates;

        public BookingPage(Accommodation accommodation, User guest,  ReservationService reservationService)
        {
            InitializeComponent();
            _accommodation = accommodation;
            _guest = guest;
            _reservationService = reservationService;
            
        }

        private void FindDatesClick(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NightsInput.Text, out int nights) || nights < _accommodation.MinReservationDays)
            {
                MessageBox.Show($"Number of nights for this accommodation must be a number ≥ {_accommodation.MinReservationDays}.");
                return;
            }


            if (FromDatePicker.SelectedDate == null || ToDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both from and to dates.");
                return;
            }

            DateTime from = FromDatePicker.SelectedDate.Value;
            DateTime to = ToDatePicker.SelectedDate.Value;

            if (to < from)
            {
                MessageBox.Show("End date must be after start date.");
                return;
            }

            _availableDates = _reservationService.FindAvailableStartDates(_accommodation.Id, from, to, nights);

            if (_availableDates.Count == 0)
            {
                // Tražimo van opsega dodatno (sledećih 30 dana)
                var altFrom = to.AddDays(1);
                var altTo = altFrom.AddDays(30);
                _availableDates = _reservationService.FindAvailableStartDates(_accommodation.Id, altFrom, altTo, nights);

                if (_availableDates.Count == 0)
                {
                    MessageBox.Show("No available dates found even outside selected range.");
                    return;
                }

                MessageBox.Show("No dates found in selected range. Showing alternatives.");
            }

            //AvailableDatesBox.ItemsSource = _availableDates;
            AvailableDatesBox.ItemsSource = _availableDates.Select(d => $"{d:yyyy-MM-dd} → {d.AddDays(nights):yyyy-MM-dd}").ToList();
            AvailableDatesBox.Visibility = Visibility.Visible;
            GuestsInput.Visibility = Visibility.Visible;
            GuestsLabel.Visibility = Visibility.Visible;
            //AvailableDatesBox.SelectedIndex = 0;
            ConfirmButton.Visibility = Visibility.Visible;

        }

        private void ConfirmReservationClick(object sender, RoutedEventArgs e)
        {

            if (AvailableDatesBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a date.");
                return;
            }

            if (!int.TryParse(GuestsInput.Text, out int guests) || guests < 1 || guests > _accommodation.MaxGuestsNumber)
            {
                MessageBox.Show($"Number of guests for this accommodation must be ≤ {_accommodation.MaxGuestsNumber}.");
                return;
            }

            int nights = int.Parse(NightsInput.Text);
            DateTime selectedStart = _availableDates[AvailableDatesBox.SelectedIndex];

            var reservation = new Reservation
            {
                Id = _reservationService.GetNextId(),
                GuestId = _guest.Id,
                AccommodationId = _accommodation.Id,
                CheckInDate = selectedStart,
                NumberOfNights = nights,
                NumberOfGuests = guests
            };

            _reservationService.CreateReservation(reservation);
                MessageBox.Show("Reservation confirmed!");
                NavigationService.GoBack();
            
        }
    }
}
