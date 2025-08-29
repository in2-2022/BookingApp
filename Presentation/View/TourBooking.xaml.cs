using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;

namespace BookingApp.Presentation.View;

public partial class TourBooking : Page
{
    public User LoggedInUser { get; set; }
    private Tour _selectedTour;
    private List<TourParticipant> _participants;
    


    private readonly TourReservationService _reservationService;

    public TourBooking(Tour selectedTour)
    {
        InitializeComponent();
        _selectedTour = selectedTour;

        // Inicijalizacija servisa sa repozitorijumima
        _reservationService = new TourReservationService(new TourRepository(), new TourReservationRepository());
        _participants = new List<TourParticipant>();

        this.Title = $"Rezervacija ture: {_selectedTour.Name}";
    }

    private void AddParticipantsBtn_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(PeopleCountTextBox.Text, out int count) || count <= 0)
        {
            MessageBox.Show("Enter the correct number of people.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_selectedTour.MaxNumberOfTourists < count)
        {
            MessageBox.Show($"Not enough spots. Available: {_selectedTour.MaxNumberOfTourists}", "Not enough spots", MessageBoxButton.OK, MessageBoxImage.Information);
            if (_selectedTour.MaxNumberOfTourists == 0)
                ShowAlternatives();
            return;
        }

        _participants = Enumerable.Range(0, count)
                                  .Select(_ => new TourParticipant())
                                  .ToList();
        ParticipantsGrid.ItemsSource = null;
        ParticipantsGrid.ItemsSource = _participants;
    }

    private void ReserveButton_Click(object sender, RoutedEventArgs e)
    {
        ParticipantsGrid.CommitEdit();
        ParticipantsGrid.Items.Refresh();

        if (_reservationService.MakeReservation(_selectedTour, _participants, out string message))
        {
            MessageBox.Show(message, "Reservation accepted", MessageBoxButton.OK, MessageBoxImage.Information);
            this.NavigationService.GoBack();
        }
        else
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.NavigationService.GoBack();
    }

    private void ShowAlternatives()
    {
        var alternatives = _reservationService.GetAlternativeTours(_selectedTour);
        if (alternatives.Any())
        {
            AlternativesPanel.Visibility = Visibility.Visible;
            AlternativesList.ItemsSource = alternatives;
        }
        else
        {
            MessageBox.Show("No alternative tours available.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void AlternativesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (AlternativesList.SelectedItem is Tour altTour)
        {
            _selectedTour = altTour;
            this.Title = $"Tour Reservation: {_selectedTour.Name}";
            AlternativesPanel.Visibility = Visibility.Collapsed;
            MessageBox.Show($"You chose: {altTour.Name}. Enter number of people again.", "New reservation", MessageBoxButton.OK, MessageBoxImage.Information);

            PeopleCountTextBox.Clear();
            ParticipantsGrid.ItemsSource = null;
            _participants.Clear();
        }
    }

    private void ReserveAlternativeBtn_Click(object sender, RoutedEventArgs e)
    {
        AlternativesList_SelectionChanged(sender, null);
    }

    private void CancelAlternativeBtn_Click(object sender, RoutedEventArgs e)
    {
        AlternativesList.SelectedItem = null;
        AlternativesPanel.Visibility = Visibility.Collapsed;
    }
}
