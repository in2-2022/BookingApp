using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.ViewModels;

namespace BookingApp.Presentation.ViewModel;

public class TourBookingViewModel : ViewModelBase
    {
        private readonly TourReservationService _reservationService;
        
        public Action GoBackAction { get; set; }

        public User LoggedInUser { get; set; }
        public Tour SelectedTour { get; private set; }

        // Input properties
        private int _peopleCount;
        public int PeopleCount
        {
            get => _peopleCount;
            set => SetProperty(ref _peopleCount, value);
        }

        private ObservableCollection<TourParticipant> _participants;
        public ObservableCollection<TourParticipant> Participants
        {
            get => _participants;
            set => SetProperty(ref _participants, value);
        }

        // Alternatives
        private ObservableCollection<Tour> _alternativeTours;
        public ObservableCollection<Tour> AlternativeTours
        {
            get => _alternativeTours;
            set => SetProperty(ref _alternativeTours, value);
        }

        private bool _areAlternativesVisible;
        public bool AreAlternativesVisible
        {
            get => _areAlternativesVisible;
            set => SetProperty(ref _areAlternativesVisible, value);
        }

        private Tour _selectedAlternative;
        public Tour SelectedAlternative
        {
            get => _selectedAlternative;
            set => SetProperty(ref _selectedAlternative, value);
        }

        // Commands
        public ICommand AddParticipantsCommand { get; }
        public ICommand ReserveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ReserveAlternativeCommand { get; }
        public ICommand CancelAlternativeCommand { get; }
        
        public ICommand GoBackCommand { get; }

        public TourBookingViewModel(Tour selectedTour)
        {
            SelectedTour = selectedTour;
            //LoggedInUser = loggedInUser;

            _reservationService = new TourReservationService(new TourRepository(), new TourReservationRepository());
            Participants = new ObservableCollection<TourParticipant>();
            AlternativeTours = new ObservableCollection<Tour>();
            AreAlternativesVisible = false;

            AddParticipantsCommand = new RelayCommand(_ => AddParticipants());
            ReserveCommand = new RelayCommand(_ => Reserve());
            CancelCommand = new RelayCommand(_ => Cancel());
            ReserveAlternativeCommand = new RelayCommand(_ => ReserveAlternative());
            CancelAlternativeCommand = new RelayCommand(_ => CancelAlternative());
            GoBackCommand = new RelayCommand(_ => GoBackAction?.Invoke());
        }

        private void AddParticipants()
        {
            if (PeopleCount <= 0)
            {
                MessageBox.Show("Enter the correct number of people.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedTour.MaxNumberOfTourists < PeopleCount)
            {
                MessageBox.Show($"Not enough spots. Available: {SelectedTour.MaxNumberOfTourists}", "Not enough spots", MessageBoxButton.OK, MessageBoxImage.Information);
                if (SelectedTour.MaxNumberOfTourists == 0)
                    ShowAlternatives();
                return;
            }

            Participants = new ObservableCollection<TourParticipant>(
                Enumerable.Range(0, PeopleCount).Select(_ => new TourParticipant())
            );
        }

        private void Reserve()
        {
            if (_reservationService.MakeReservation(SelectedTour, Participants.ToList(), out string message))
            {
                MessageBox.Show(message, "Reservation accepted", MessageBoxButton.OK, MessageBoxImage.Information);
                GoBack();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel()
        {
            GoBack();
        }

        private void ShowAlternatives()
        {
            var alternatives = _reservationService.GetAlternativeTours(SelectedTour);
            if (alternatives.Any())
            {
                AlternativeTours = new ObservableCollection<Tour>(alternatives);
                AreAlternativesVisible = true;
            }
            else
            {
                MessageBox.Show("No alternative tours available.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ReserveAlternative()
        {
            if (SelectedAlternative != null)
            {
                SelectedTour = SelectedAlternative;
                AreAlternativesVisible = false;
                Participants.Clear();
                PeopleCount = 0;

                MessageBox.Show($"You chose: {SelectedAlternative.Name}. Enter number of people again.", "New reservation", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelAlternative()
        {
            SelectedAlternative = null;
            AreAlternativesVisible = false;
        }

        private void GoBack()
        {
            var navService = System.Windows.Navigation.NavigationService.GetNavigationService(
                Application.Current.Windows[0].Content as System.Windows.DependencyObject);
            if (navService != null && navService.CanGoBack)
                navService.GoBack();
        }
    }