using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repository;

namespace BookingApp.ViewModels
{
    internal class TourReviewsViewModel
    {
        private readonly TourReviewRepository _tourReviewRepository;
        private readonly TourService _tourService;
        private readonly VisitorService _visitorService;

        public List<TourReviewDisplayDto> TourReviews { get; set; }

        public TourReviewsViewModel()
        {
            _tourReviewRepository = new TourReviewRepository();
            _tourService = new TourService();
            _visitorService = new VisitorService();
            TourReviews = new List<TourReviewDisplayDto>();

            ShowReviews();
        }
        
        public void ShowReviews()
        {
            TourReviews.Clear(); // da se lista resetuje pri svakom pozivu

            // Load data directly from CSV
            var reviews = _tourReviewRepository.GetAll();
            
            foreach (var review in reviews)
            {
                // Look up tour name and tourist name only for display
                var tour = _tourService.GetById(review.TourId);
                var tourName = tour?.Name ?? "Nepoznata tura";
                
                var tourist = _visitorService.GetById(review.TouristId);
                var touristName = tourist != null ? $"{tourist.Name} {tourist.Surname}" : "Nepoznat turista";

                TourReviews.Add(new TourReviewDisplayDto
                {
                    Id = review.Id,
                    TourName = tourName,
                    AverageGrade = (float)Math.Round(
                        (review.GuideKnowledge + review.GuideLanguageSkills + review.TourGrade) / 3.0f, 2),
                    TouristName = touristName,
                    BonusComment = review.BonusComment ?? "",
                    ArrivalKeyPoint = review.ArrivalKeyPoint ?? "",
                    CreatedAt = review.CreatedAt,
                    IsReported = review.IsReported // Load directly from CSV
                });
            }
        }

        public void ReportReview(int reviewId)
        {
            // Only change IsReported from False to True in CSV
            _tourReviewRepository.ReportReview(reviewId);
        }
    }
}