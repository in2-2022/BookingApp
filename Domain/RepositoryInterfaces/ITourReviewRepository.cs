using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface ITourReviewRepository
{
    List<TourReview> GetAll();
    TourReview GetById(int id);
    List<TourReview> GetByTourId(int tourId);
    List<TourReview> GetByTourRealizationId(int tourRealizationId);
    float GetAverageRatingById(int tourId);
    bool IsAlreadyReviewed(int tourRealizationId, int touristId);
    void Add(TourReview review);
    void Update(TourReview review);
    void Delete(TourReview review);
    void ReportReview(int reviewId);
}