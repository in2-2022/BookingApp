using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    internal class TourReviewsViewModel
    {
        private readonly TourReviewService _tourReviewService;
        private readonly TourService _tourService;
        private readonly VisitorService _visitorService;

        public List<TourReviewDto> TourReviews { get; set; }

        public TourReviewsViewModel()
        {
            _tourReviewService = new TourReviewService();
            _tourService = new TourService();
            _visitorService = new VisitorService();
            TourReviews = new List<TourReviewDto>();
            ShowReviews();

        }

        public void ShowReviews()
        {
            _tourReviewService.GetAll().ForEach(review => TourReviews.Add(new TourReviewDto(
                review.Id,
                _tourService.GetById(review.TourId).Name,
                (float)Math.Round((float)(review.GuideKnowledge+review.TourGrade+review.GuideLanguageSkills)/3, 2),
                _visitorService.GetById(review.TouristId).Name + " " +
                _visitorService.GetById(review.TouristId).Surname)));
        }

        public void ReportReview(int reviewId)
        {
            _tourReviewService.ReportReview(reviewId);
        }
    }
}