using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.ViewModel
{
    public class GuestProfilePageViewModel : BaseViewModel
    {
        private readonly GuestRatingService _guestRatingService;
        private readonly User _loggedInUser;

        public GuestProfilePageViewModel(User loggedInUser, GuestRatingService guestRatingService)
        {
            _loggedInUser = loggedInUser;
            _guestRatingService = guestRatingService;

            Username = _loggedInUser.Username;

            Reviews = new ObservableCollection<GuestRatingDto>(_guestRatingService.GetRatingsForProfile(_loggedInUser.Id));

            LogoutCommand = new RelayCommand(_ => OnLogout?.Invoke());
        }

        public ObservableCollection<GuestRatingDto> Reviews { get; }

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public ICommand LogoutCommand { get; }

        // Ovo je action koji ce Page postaviti za stvarnu navigaciju
        public Action OnLogout { get; set; }
    }
}