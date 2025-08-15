using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class TourTrackingService : ITourTrackingRepository
    {
        private readonly ITourTrackingRepository _tourTrackingRepository;
        public TourTrackingService()
        {
            _tourTrackingRepository = Injector.CreateInstance<ITourTrackingRepository>();
        }
        public List<TourTracking> GetAll()
        {
            return _tourTrackingRepository.GetAll();
        }
        public List<TourTracking> GetAllRealizedTours()
        {
            return _tourTrackingRepository.GetAllEnded();
        }
        public TourTracking GetMostVisitedTour()
        {
            return _tourTrackingRepository.GetMostVisitedTour();
        }
        public TourTracking GetMostVisitedTourByYear(DateTime selectedYear) 
        {
            return _tourTrackingRepository.GetMostVisitedTourByYear(selectedYear);
        }
        public TourTracking GetById(int id)
        {
            return _tourTrackingRepository.GetById(id);
        }
        public TourTracking GetEndedById(int id)
        {
            return _tourTrackingRepository.GetEndedById(id);
        }
        public List<TourTracking> GetByDate(DateTime date)
        {
            return _tourTrackingRepository.GetByDate(date);
        }
        public List<TourTracking> GetAllTrackingsByTourId(int tourId)
        {
            return _tourTrackingRepository.GetAllTrackingsByTourId(tourId);
        }
        public TourTracking GetByTourIdAndDate(int tourId, DateTime dateTime)
        {
            return _tourTrackingRepository.GetByTourIdAndDate(tourId, dateTime);
        }
        public List<DateTime> GetAvailableDatesForTour(int tourId)
        {
            return _tourTrackingRepository.GetAvailableDatesForTour(tourId);
        }
        public List<TourTracking> GetCancellableTours()
        {
            return _tourTrackingRepository.GetCancellableTours();
        }
        public TourTracking Save(TourTracking Tracking)
        {
            return _tourTrackingRepository.Save(Tracking);
        }
        public TourTracking SaveEnded(TourTracking Tracking)
        {
            return _tourTrackingRepository.SaveEnded(Tracking);
        }
        public List<TourTracking> GetAllEnded()
        {
            return _tourTrackingRepository.GetAllEnded();
        }
        public List<TourTracking> GetAllActive()
        {
            return _tourTrackingRepository.GetAllActive();
        }
        public List<TourTracking> GetEndedByTouristId(int touristId)
        {
            return _tourTrackingRepository.GetEndedByTouristId(touristId);
        }
        public List<TourTracking> GetActiveByTouristId(int touristId)
        {
            return _tourTrackingRepository.GetActiveByTouristId(touristId);
        }
        public List<TourTracking> GetActiveByStartId(int touristId)
        {
            return _tourTrackingRepository.GetActiveByStartId(touristId);
        }
        public int NextId()
        {
            return _tourTrackingRepository.NextId();
        }
        public void Delete(TourTracking Tracking)
        {
            _tourTrackingRepository.Delete(Tracking);
        }
        public TourTracking Update(TourTracking Tracking)
        {
            return _tourTrackingRepository.Update(Tracking);
        }
        public List<int> GetVisitorsIds(int id, string keyPointName)
        {
            return _tourTrackingRepository.GetVisitorsIds( id,  keyPointName);
        }
        public int GetAvailableSpots(TourTracking Tracking)
        {
            return _tourTrackingRepository.GetAvailableSpots( Tracking );
        }
        public string GetArrivalKeyPoint(int touristId, TourTracking Tracking)
        {
            return _tourTrackingRepository.GetArrivalKeyPoint(touristId, Tracking );
        }
        public int GetAvailableSpotsForAlternativeTour(int tourId, DateTime date)
        {
            return _tourTrackingRepository.GetAvailableSpotsForAlternativeTour(tourId, date);
        }
        public int GetKeyPointStatus(TourTracking tourTracking, KeyPoint keyPoint)
        {
            List<KeyPoint> keyPoints = tourTracking.KeyPoints;
            string current = tourTracking.CurrentKeyPointName;
            int indeksAktivnog = 0;
            for(int i = 0; i < keyPoints.Count; i++)
            {
                if (keyPoints[i].KeyPointName.Equals(current))
                    indeksAktivnog = i;
            }
            for (int i = 0; i < keyPoints.Count; i++)
            {
                if (keyPoint.KeyPointName.Equals(keyPoints[i].KeyPointName))
                {

                    if (i < indeksAktivnog)
                        return -1;

                    if (i > indeksAktivnog)
                        return 1;
                }
            }
            return 0;
        }
        public List<TourTracking> GetUpcomingByTouristId(int touristId)
        {
            var activeTrackings = GetAll();
            var Trackings = activeTrackings
                .Where(Tracking => !Tracking.IsActive && Tracking.StartDateTime > DateTime.Now && Tracking.KeyPoints.Any(kp => kp.CheckedVisitorsIds.Contains(touristId)))
                .ToList();
            return Trackings;
        }
    }
}