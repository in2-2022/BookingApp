using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface ITourTrackingRepository
    {
        List<TourTracking> GetAll();
        List<TourTracking> GetAllEnded();
        List<TourTracking> GetAllActive();
        TourTracking GetById(int id);
        TourTracking GetEndedById(int id);
        List<TourTracking> GetByDate(DateTime date);
        List<TourTracking> GetAllByTourId(int tourId);
        TourTracking GetByTourIdAndDate(int tourId, DateTime dateTime);
        List<DateTime> GetAvailableDatesForTour(int tourId);
        List<TourTracking> GetActiveByStartId(int touristId);

        TourTracking GetMostVisitedTourByYear(DateTime selectedYear);
        TourTracking GetMostVisitedTour();
        
        TourTracking MarkNextKeyPointVisited(int trackingId);
        TourTracking AddVisitorToTracking(int trackingId, int touristId);
        bool IsTourFinished(TourTracking tracking);
        
        List<TourTracking> GetCancellableTours();
        TourTracking Save(TourTracking tracking);
        TourTracking SaveEnded(TourTracking tracking);
        List<int> GetVisitorsIds(int id, string keyPointName);
        int GetAvailableSpots(TourTracking tracking);
        string GetArrivalKeyPoint(int touristId, TourTracking tracking);
        int NextId();
        void Delete(TourTracking tracking);
        TourTracking Update(TourTracking tracking);

        TourTracking StartTour(int tourId, DateTime startDateTime, int maxVisitorCount, List<KeyPoint> keyPoints,
            string currentKeyPointName, List<int> startVisitorsIds);

        TourTracking EndTour(int trackingId);
    }
}

