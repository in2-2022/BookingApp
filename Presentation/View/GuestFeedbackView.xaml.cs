using BookingApp.Services;
using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services.Dtos;

namespace BookingApp.Presentation.View
{
    public partial class GuestFeedbackView : Page
    {
        private OwnerRatingService _ownerRatingService;
        
        private UserService _userService;
        private AccommodationService _accommodationService;
        public User LoggedInUser { get; set; }

        public GuestFeedbackView(User loggedInUser)
        {
            InitializeComponent();
            _ownerRatingService = new OwnerRatingService();
            _userService = new UserService();
            _accommodationService = new AccommodationService();
            LoggedInUser = loggedInUser;
            LoadFeedback();
        }


        private void LoadFeedback()
        {
            var ratings = _ownerRatingService.GetGuestFeedbackForOwner(LoggedInUser.Id);
            
            var feedbackList = ratings.Select(r => new OwnerRatingDto
            {
                GuestName = _userService.GetGuestNameById(r.GuestId), 
                AccommodationName = _accommodationService.GetAccommodationNameById(r.AccommodationId), 
                Cleanliness = r.Cleanliness,
                OwnerCorrectness = r.OwnerCorectness,
                ImagePaths = r.ImagePaths,
                Comment = r.Comment
            }).ToList();
            
            FeedbackList.ItemsSource = feedbackList;
            Console.WriteLine(string.Join("\n", feedbackList.Select(r => r.Comment)));
        }
    }
}