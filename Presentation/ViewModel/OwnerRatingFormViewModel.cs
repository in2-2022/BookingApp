using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;

namespace BookingApp.Presentation.ViewModel
{
    public class OwnerRatingFormViewModel : BaseViewModel
    {
        private readonly OwnerRatingService _ownerRatingService;
        private readonly ReservationService _reservationService;
        private readonly AccommodationService _accommodationService;

        private readonly User _guest;
        private readonly int _reservationId;

        public ObservableCollection<string> ImagePaths { get; } = new();
        public bool IsTooLong => !string.IsNullOrEmpty(Comment) && Comment.Length > 300;
        
        private int _cleanlinessRating;
        public int CleanlinessRating
        {
            get => _cleanlinessRating;
            set { _cleanlinessRating = value; OnPropertyChanged(); }
        }

        private int _correctnessRating;
        public int CorrectnessRating
        {
            get => _correctnessRating;
            set { _correctnessRating = value; OnPropertyChanged(); }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsTooLong)); }
        }
        public bool CanConfirm => !IsTooLong;

        public ICommand ConfirmCommand { get; }
        //public ICommand AddImageCommand { get; }

        public event Action<Page> OnRequestNavigation;

        public OwnerRatingFormViewModel(int reservationId, User guest,
            OwnerRatingService ownerRatingService,
            AccommodationService accommodationService,
            ReservationService reservationService)
        {
            _reservationId = reservationId;
            _guest = guest;
            _ownerRatingService = ownerRatingService;
            _accommodationService = accommodationService;
            _reservationService = reservationService;

            ConfirmCommand = new RelayCommand(_ => Confirm(), _ => CanConfirm);
            //AddImageCommand = new RelayCommand(AddImage);
        }

        private void Confirm()
        {
            var reservation = _reservationService.GetReservationById(_reservationId);
            if (reservation == null)
            {
                MessageBox.Show("Reservation not found.");
                return;
            }
            var rating = BuildOwnerRating(reservation);
            _ownerRatingService.SubmitRating(rating);
            NotifyAndNavigate();

        }

        private OwnerRating BuildOwnerRating(Reservation reservation)
        {
            var accommodation = _accommodationService.GetById(reservation.AccommodationId);
            
            return new OwnerRating
            {
                Id = _ownerRatingService.GetNextId(),
                GuestId = _guest.Id,
                OwnerId = accommodation.OwnerId,
                AccommodationId = reservation.AccommodationId,
                ReservationId = reservation.Id,
                Cleanliness = CleanlinessRating,
                OwnerCorectness = CorrectnessRating,
                Comment = Comment,
                ImagePaths = ImagePaths.ToList(),
                RatedAt = DateTime.Now
            };
            
        }

        private void NotifyAndNavigate()
        {
            var result = MessageBox.Show(
                "Your rating is confirmed.\nClick OK to be redirected to the Home page.",
                "Rating Submitted",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            if (result == MessageBoxResult.OK)
            {
                OnRequestNavigation?.Invoke(new GuestHomePage(_guest));
            }
        }

      /*  private void AddImage(object obj)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select an Image",
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Multiselect = false,
                InitialDirectory = System.IO.Path.GetFullPath("../../../Resources/Images")
            };

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                string selectedPath = dialog.FileName;
                // Resolve project root
                string projectRoot = System.IO.Path.GetFullPath("../");

                // Make relative path
                Uri fullPathUri = new Uri(selectedPath);
                Uri relativeUri = new Uri(projectRoot);
                string relativePath = relativeUri.MakeRelativeUri(fullPathUri).ToString();

                relativePath = relativePath.Replace('\\', '/');

                ImagePaths.Add(relativePath);
            }
        } */
    }
}
