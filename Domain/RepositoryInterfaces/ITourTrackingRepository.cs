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
        List<TourTracking> GetAllTrackingsByTourId(int tourId);
        TourTracking GetByTourIdAndDate(int tourId, DateTime dateTime);
        List<DateTime> GetAvailableDatesForTour(int tourId);

        TourTracking GetMostVisitedTourByYear(DateTime selectedYear);
        TourTracking GetMostVisitedTour();

        List<TourTracking> GetCancellableTours();
        TourTracking Save(TourTracking tracking);
        TourTracking SaveEnded(TourTracking tracking);
        List<TourTracking> GetEndedByTouristId(int touristId);
        List<TourTracking> GetActiveByTouristId(int touristId);
        List<TourTracking> GetActiveByStartId(int touristId);
        List<int> GetVisitorsIds(int id, string keyPointName);
        int GetAvailableSpots(TourTracking tracking);
        string GetArrivalKeyPoint(int touristId, TourTracking tracking);
        int NextId();
        void Delete(TourTracking tracking);
        TourTracking Update(TourTracking tracking);
        int GetAvailableSpotsForAlternativeTour(int tourId, DateTime date);
    }
}

