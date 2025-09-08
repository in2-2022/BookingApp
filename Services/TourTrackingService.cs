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
        
        public List<TourTracking> GetAllByTourId(int tourId)
        {
            return _tourTrackingRepository.GetAllByTourId(tourId);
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
        
        public TourTracking Save(TourTracking tracking)
        {
            return _tourTrackingRepository.Save(tracking);
        }
        
        public TourTracking SaveEnded(TourTracking tracking)
        {
            return _tourTrackingRepository.SaveEnded(tracking);
        }
        
        public List<TourTracking> GetAllEnded()
        {
            return _tourTrackingRepository.GetAllEnded();
        }
        
        public List<TourTracking> GetAllActive()
        {
            return _tourTrackingRepository.GetAllActive();
        }
        
        public List<TourTracking> GetActiveByStartId(int touristId)
        {
            return _tourTrackingRepository.GetActiveByStartId(touristId);
        }        
        
        public int NextId()
        {
            return _tourTrackingRepository.NextId();
        }
        
        public void Delete(TourTracking tracking)
        {
            _tourTrackingRepository.Delete(tracking);
        }
        
        public TourTracking Update(TourTracking tracking)
        {
            return _tourTrackingRepository.Update(tracking);
        }
        
        public List<int> GetVisitorsIds(int id, string keyPointName)
        {
            return _tourTrackingRepository.GetVisitorsIds(id, keyPointName);
        }
        
        public int GetAvailableSpots(TourTracking tracking)
        {
            return _tourTrackingRepository.GetAvailableSpots(tracking);
        }
        
        public string GetArrivalKeyPoint(int touristId, TourTracking tracking)
        {
            return _tourTrackingRepository.GetArrivalKeyPoint(touristId, tracking);
        }

        public List<TourTracking> GetTodayTours()
        {
            return GetByDate(DateTime.Now);
        }
        
        public TourTracking MarkNextKeyPointVisited(int trackingId)
        {
            return _tourTrackingRepository.MarkNextKeyPointVisited(trackingId);
        }

        public TourTracking AddVisitorToTracking(int trackingId, int visitorId)
        {
            return _tourTrackingRepository.AddVisitorToTracking(trackingId, visitorId);
        }

        public bool IsTourFinished(TourTracking tracking)
        {
            return _tourTrackingRepository.IsTourFinished(tracking);
        }

        public int GetKeyPointStatus(TourTracking tourTracking, KeyPoint keyPoint)
        {
            if (tourTracking == null || keyPoint == null || tourTracking.KeyPoints == null)
                return 0; // Not visited
            
            List<KeyPoint> keyPoints = tourTracking.KeyPoints;
            string current = tourTracking.CurrentKeyPointName;
            
            int currentIndex = -1;
            int targetIndex = -1;
            
            // Find indices
            for(int i = 0; i < keyPoints.Count; i++)
            {
                if (keyPoints[i].KeyPointName.Equals(current))
                    currentIndex = i;
                if (keyPoint.KeyPointName.Equals(keyPoints[i].KeyPointName))
                    targetIndex = i;
            }
            
            if (targetIndex == -1) return 0; // KeyPoint not found
            
            if (targetIndex < currentIndex)
                return 2; // Completed
            else if (targetIndex == currentIndex)
                return 1; // Current/Active
            else
                return 0; // Not visited yet
        }
        
        public TourTracking StartTour(int tourId, DateTime startDateTime, int maxVisitorCount, List<KeyPoint> keyPoints, string currentKeyPointName, List<int> startVisitorsIds)
        {
            return _tourTrackingRepository.StartTour(tourId, startDateTime, maxVisitorCount, keyPoints, currentKeyPointName, startVisitorsIds);
        }

        public TourTracking EndTour(int trackingId)
        {
            return _tourTrackingRepository.EndTour(trackingId);
        }
    }
}