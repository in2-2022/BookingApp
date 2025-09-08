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
        private readonly TourReviewService _tourReviewService;
        private readonly TourService _tourService;
        private readonly VisitorService _visitorService;
        private readonly TourReviewRepository _tourReviewRepository;

        public List<TourReviewDto> TourReviews { get; set; }

        public TourReviewsViewModel()
        {
            _tourReviewService = new TourReviewService();
            _tourService = new TourService();
            _visitorService = new VisitorService();
            TourReviews = new List<TourReviewDto>();
            _tourReviewRepository = new TourReviewRepository(); 

            ShowReviews();

        }
        
        public void ShowReviews()
        {
            TourReviews.Clear(); // da se lista resetuje pri svakom pozivu

            _tourReviewRepository.GetAll().ForEach(review =>
            {
                var tourName = _tourService.GetById(review.TourId).Name;
                var tourist = _visitorService.GetById(review.TouristId);
                var touristName = tourist.Name + " " + tourist.Surname;
                var averageGrade = (float)Math.Round(
                    (review.GuideKnowledge + review.TourGrade + review.GuideLanguageSkills) / 3.0f, 2);

                var bonusComment = review.BonusComment;
                var arrivalKeyPoint = review.ArrivalKeyPoint;
                var createdAt = review.CreatedAt;

                TourReviews.Add(new TourReviewDto(

                ));
            });
        }



        public void ReportReview(int reviewId)
        {
            _tourReviewService.ReportReview(reviewId);
        }
    }
}