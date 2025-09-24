using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Presentation.View;
using BookingApp.Services;
using MessageBox = System.Windows.MessageBox;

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
            set { _cleanlinessRating = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CanConfirm));
            }
        }

        private int _correctnessRating;
        public int CorrectnessRating
        {
            get => _correctnessRating;
            set { _correctnessRating = value; OnPropertyChanged();
                OnPropertyChanged(nameof(CanConfirm));
            }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsTooLong));
                OnPropertyChanged(nameof(CanConfirm));
            }
        }
        public bool CanConfirm =>
            !IsTooLong &&
            CleanlinessRating > 0 &&
            CorrectnessRating > 0 &&
            !string.IsNullOrWhiteSpace(Comment);


        public ICommand ConfirmCommand { get; }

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
            var question = System.Windows.Forms.MessageBox.Show(
                "Are You sure You want to confirm this rating.",
                "Rating Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (question == DialogResult.Yes)
            {
                _ownerRatingService.SubmitRating(rating);
                NotifyAndNavigate();
            }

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
                "Your rating is confirmed.",
                "Rating Confirmed",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

           if (result == MessageBoxResult.OK)
            {
                OnRequestNavigation?.Invoke(new GuestBookingsPage(_guest));
            } 
        }
        
    }
}
