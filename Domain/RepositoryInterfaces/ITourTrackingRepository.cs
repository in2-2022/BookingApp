using BookingApp.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.RepositoryInterfaces
{
    public interface ITourTrackingRepository
    {
       
        List<TourTracking> GetAll();
        TourTracking GetById(int id);
        TourTracking Save(TourTracking tracking);
        TourTracking Update(TourTracking tracking);
        void Delete(TourTracking tracking);
        int NextId();

        
        List<TourTracking> GetAllEnded();
        TourTracking GetEndedById(int id);
        TourTracking SaveEnded(TourTracking tracking);

        
        List<TourTracking> GetByDate(DateTime date);
        List<TourTracking> GetAllByTourId(int tourId);
        TourTracking GetByTourIdAndDate(int tourId, DateTime dateTime);
        List<DateTime> GetAvailableDatesForTour(int tourId);

       
        List<TourTracking> GetAllActive();
        List<TourTracking> GetActiveByStartId(int touristId);
        List<TourTracking> GetCancellableTours();

       
        TourTracking StartTour(int tourId, DateTime startDateTime, int maxVisitorCount, List<KeyPoint> keyPoints, string currentKeyPointName, List<int> startVisitorsIds);
        TourTracking EndTour(int trackingId);
        TourTracking MarkNextKeyPointVisited(int trackingId);
        TourTracking AddVisitorToTracking(int trackingId, int touristId);
        bool IsTourFinished(TourTracking tracking);

        List<int> GetVisitorsIds(int id, string keyPointName);
        string GetArrivalKeyPoint(int touristId, TourTracking tracking);
        int GetAvailableSpots(TourTracking tracking);

  
        TourTracking GetMostVisitedTour();
        TourTracking GetMostVisitedTourByYear(DateTime selectedYear);
    }
}