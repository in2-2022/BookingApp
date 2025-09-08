using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Services.Dtos;
using BookingApp.ViewModels;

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
        public void SubmitReview(TourReviewDto reviewDto)
        {
            if (!CanReview(reviewDto.TourRealizationId, reviewDto.TouristId))
                throw new InvalidOperationException("Turista je već ostavio recenziju za ovu turu.");

            var review = new TourReview
            {
                TourId = reviewDto.TourId,
                TourRealizationId = reviewDto.TourRealizationId,
                TouristId = reviewDto.TouristId,
                GuideKnowledge = reviewDto.KnowledgeRating,
                GuideLanguageSkills = reviewDto.LanguageRating,
                TourGrade = reviewDto.InterestingnessRating,
                BonusComment = reviewDto.Comment,
                Images = reviewDto.Images ?? new List<string>(),
                CreatedAt = reviewDto.CreatedAt,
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