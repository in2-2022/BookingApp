using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Services;

public class TourReviewService
{
    private readonly TourReviewRepository _reviewRepository;

        public TourReviewService()
        {
            _reviewRepository = new TourReviewRepository();
        }
        
        /// Proverava da li turista može da ostavi ocenu za određenu realizaciju ture
        public bool CanReview(int tourRealizationId, int touristId)
        {
            // turista može oceniti samo ako već nije ocenio tu realizaciju
            return !_reviewRepository.IsAlreadyReviewed(tourRealizationId, touristId);
        }

    
        /// Dodaje novu recenziju
        public void SubmitReview(
            int tourId,
            int tourRealizationId,
            int touristId,
            int knowledgeRating,
            int languageRating,
            int interestingnessRating,
            string comment,
            List<string> images)
        {
            if (!CanReview(tourRealizationId, touristId))
                throw new InvalidOperationException("Turista je već ostavio recenziju za ovu turu.");

            var review = new TourReview
            {
                TourId = tourId,
                TourRealizationId = tourRealizationId,
                TouristId = touristId,
                GuideKnowledge = knowledgeRating,
                GuideLanguageSkills = languageRating,
                TourGrade = interestingnessRating,
                BonusComment = comment,
                Images = images ?? new List<string>(),
                CreatedAt = DateTime.Now,
                IsReported = false
            };

            _reviewRepository.Add(review);
        }
        
        public List<TourReview> GetAll()
        {
            return _reviewRepository.GetAll();
        }        
        
        /// Vraća sve recenzije za turu
   
        public List<TourReview> GetReviewsForTour(int tourId)
        {
            return _reviewRepository.GetByTourId(tourId);
        }

      
        /// Vraća sve recenzije koje je ostavio turistа

        public List<TourReview> GetReviewsByTourist(int touristId)
        {
            return _reviewRepository.GetAll()
                .Where(r => r.TouristId == touristId)
                .ToList();
        }


        /// Računa prosečnu ocenu za turu

        /*public double GetAverageRating(int tourId)
        {
            var reviews = _reviewRepository.GetByTourId(tourId);
            if (!reviews.Any()) return 0;

            // ovde možeš odlučiti da li uzimaš prosek od tri kategorije
            return reviews.Average(r => r.GetAverageRating());
        }*/

   
        /// Obeležava recenziju kao prijavljenu
        public void ReportReview(int reviewId)
        {
            _reviewRepository.ReportReview(reviewId);
        }


        /// Briše recenziju
        public void DeleteReview(int reviewId)
        {
            var review = _reviewRepository.GetById(reviewId);
            if (review != null)
            {
                _reviewRepository.Delete(review);
            }
        }
}