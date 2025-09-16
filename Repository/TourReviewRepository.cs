using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class TourReviewRepository : ITourReviewRepository
{
    private const string FilePath = "../../../Resources/Data/tour-reviews.csv";
        private readonly Serializer<TourReview> _serializer;

        private List<TourReview> _tourReviews;

        public TourReviewRepository()
        {
            _serializer = new Serializer<TourReview>();
            _tourReviews = _serializer.FromCSV(FilePath);
        }

        public List<TourReview> GetAll()
        {
            _tourReviews = _serializer.FromCSV(FilePath);
            return _tourReviews;
        }
        
        public TourReview GetById(int id)
        {
            _tourReviews = _serializer.FromCSV(FilePath);
            return _tourReviews.FirstOrDefault(r => r.Id == id);
        }

        public float GetAverageRatingById(int tourId)
        {
            int totalRatings = 0;
            int numberOfRatings = 0;

            List<TourReview> tourReviews = GetAll();
            foreach(TourReview r in tourReviews)
            {
                if (r.TourId == tourId)
                {
                    totalRatings += r.TourGrade;
                    numberOfRatings++;
                }
            }
            if (numberOfRatings == 0)
                return 0;
            return totalRatings / numberOfRatings; 
        }
        public List<TourReview> GetByTourId(int tourId)
        {
            _tourReviews = _serializer.FromCSV(FilePath);
            return _tourReviews.Where(r => r.TourId == tourId).ToList();
        }

        public List<TourReview> GetByTourRealizationId(int tourRealizationId)
        {
            _tourReviews = _serializer.FromCSV(FilePath);
            return _tourReviews.Where(r => r.TourRealizationId == tourRealizationId).ToList();
        }

        public bool IsAlreadyReviewed(int tourRealizationId, int touristId)
        {
            _tourReviews = GetByTourRealizationId(tourRealizationId);
            return _tourReviews.Any(review => review.TouristId == touristId);
        }

        public void Add(TourReview review)
        {
            review.Id = 0;
            if (_tourReviews.Count > 0)
                review.Id = _tourReviews.Last().Id + 1;
            _tourReviews.Add(review);
            _serializer.ToCSV(FilePath, _tourReviews);
        }

        public void ReportReview(int reviewId)
        {
            var reportedReview = GetById(reviewId);
            reportedReview.IsReported = true;
            Update(reportedReview);
        }

        public void Update(TourReview review)
        {
            var existingReview = GetById(review.Id);
            if (existingReview != null)
            {
                _tourReviews.Remove(existingReview);
                _tourReviews.Add(review);
                _serializer.ToCSV(FilePath, _tourReviews);
            }
        }

        public void Delete(TourReview review)
        {
            if (review != null)
            {
                _tourReviews.Remove(review);
                _serializer.ToCSV(FilePath, _tourReviews);
            }
        }
}