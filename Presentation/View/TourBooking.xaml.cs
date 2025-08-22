using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Presentation.View;

public partial class TourBooking : Page
{
        public User LoggedInUser { get; set; }
    
         private Tour _selectedTour;                   // tura koju turista pokušava da rezerviše
        private readonly TourRepository _tourRepo;    // za rad sa turama
        private readonly TourReservationRepository _reservationRepo; // za čuvanje rezervacija

        private List<TourParticipant> _participants;      // privremena lista učesnika

        public TourBooking(Tour selectedTour)
        {
            InitializeComponent();
            _selectedTour = selectedTour;

            _tourRepo = new TourRepository();
            _reservationRepo = new TourReservationRepository();

            _participants = new List<TourParticipant>();

            this.Title = $"Rezervacija ture: {_selectedTour.Name}";
        }

        // Klik na dugme "Unesi učesnike"
        private void AddParticipantsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PeopleCountTextBox.Text, out int peopleCount) || peopleCount <= 0)
            {
                MessageBox.Show("Enter the correct number of people.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Proveri kapacitet
            if (_selectedTour.MaxNumberOfTourists < peopleCount)
            {
                MessageBox.Show($"There are not enough spots on this tour. There are {_selectedTour.MaxNumberOfTourists} available spots left.", 
                                "Not enough spots", 
                                MessageBoxButton.OK, MessageBoxImage.Information);

                // Ako je tura popunjena -> prikaži alternative
                if (_selectedTour.MaxNumberOfTourists == 0)
                {
                    ShowAlternatives();
                }
                return;
            }

            // Popuni grid praznim redovima za unos učesnika
            _participants = new List<TourParticipant>();
            for (int i = 0; i < peopleCount; i++)
            {
                _participants.Add(new TourParticipant { FirstName = "", LastName = "", Age = 0 });
            }
            ParticipantsGrid.ItemsSource = null;
            ParticipantsGrid.ItemsSource = _participants;
        }

        // Klik na "Rezerviši"
        private void ReserveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_participants == null || _participants.Count == 0)
            {
                MessageBox.Show("Enter the participants first.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Osveži unete podatke iz grida
            ParticipantsGrid.CommitEdit();
            ParticipantsGrid.Items.Refresh();

            if (_participants.Any(p => string.IsNullOrWhiteSpace(p.FirstName) || string.IsNullOrWhiteSpace(p.LastName)))
            {
                MessageBox.Show("Enter information for all participants.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kreiraj rezervaciju
            var reservation = new TourReservation
            {
                TourRealizationId = _selectedTour.Id,
                Participants = new List<TourParticipant>(_participants),
                CreatedAt = DateTime.Now
            };

            // Smanji broj slobodnih mesta
            _selectedTour.MaxNumberOfTourists -= _participants.Count;
            _tourRepo.Update(_selectedTour);

            // Sačuvaj rezervaciju
            _reservationRepo.Save(reservation);

            MessageBox.Show("You have successfully booked this tour!", "Reservation accepted", MessageBoxButton.OK, MessageBoxImage.Information);
            this.NavigationService.GoBack();
        }

        // Klik na "Odustani"
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }

        // Prikaz alternativnih tura
        private void ShowAlternatives()
        {
            var alternatives = _tourRepo.GetToursByLocation(_selectedTour.Location)
                                        .Where(t => t.Id != _selectedTour.Id && t.MaxNumberOfTourists > 0)
                                        .ToList();

            if (alternatives.Count > 0)
            {
                AlternativesPanel.Visibility = Visibility.Visible;
                AlternativesList.ItemsSource = alternatives;
            }
            else
            {
                MessageBox.Show("Unfortunately, there are no alternative tours on the same location.", 
                                "Information", 
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Ako turista klikne na neku alternativnu turu
        private void AlternativesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AlternativesList.SelectedItem is Tour altTour)
            {
                _selectedTour = altTour;
                this.Title = $"Tour Reservation: {_selectedTour.Name}";
                AlternativesPanel.Visibility = Visibility.Collapsed;

                MessageBox.Show($"You have chosen an alternative tour: {altTour.Name}. Enter the number of people again.",
                                "New reservation", 
                                MessageBoxButton.OK, MessageBoxImage.Information);

                PeopleCountTextBox.Clear();
                ParticipantsGrid.ItemsSource = null;
                _participants.Clear();
            }
        }
    
        // Klik na "Reserve Selected"
        private void ReserveAlternativeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (AlternativesList.SelectedItem is not Tour altTour)
            {
                MessageBox.Show("Please select a tour from the list first.", 
                    "No selection", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _selectedTour = altTour;
            this.Title = $"Tour Reservation: {_selectedTour.Name}";

            // Sakrij panel sa alternativama
            AlternativesPanel.Visibility = Visibility.Collapsed;

            // Resetuj polja i učesnike
            PeopleCountTextBox.Clear();
            ParticipantsGrid.ItemsSource = null;
            _participants.Clear();

            MessageBox.Show($"You have chosen an alternative tour: {_selectedTour.Name}. Enter the number of people again.",
                "New reservation",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

// Klik na "Cancel"
        private void CancelAlternativeBtn_Click(object sender, RoutedEventArgs e)
        {
            AlternativesList.SelectedItem = null;
            AlternativesPanel.Visibility = Visibility.Collapsed;
        }

    
    
}