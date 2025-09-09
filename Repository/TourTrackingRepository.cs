using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;
using BookingApp.Model;

namespace BookingApp.Repository
{
    public class TourTrackingRepository : ITourTrackingRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_tracking.csv";

        private const string EndedFilePath = "../../../Resources/Data/ended_tours.csv";

        private readonly Serializer<TourTracking> _serializer;
        private List<TourTracking> _trackings;


        public TourTrackingRepository()
        {
            _serializer = new Serializer<TourTracking>();
            _trackings = _serializer.FromCSV(FilePath);
        }

        public List<TourTracking> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }


        public TourTracking GetById(int id)
        {
            _trackings = _serializer.FromCSV(FilePath);
            return _trackings.FirstOrDefault(t => t.Id == id);
        }
        public List<TourTracking> GetByDate(DateTime date)
        {
            List<TourTracking> todayTours = new List<TourTracking>();
            _trackings = _serializer.FromCSV(FilePath);
            foreach (TourTracking tracking in _trackings)
                if (tracking.StartDateTime.Date == date.Date)
                    todayTours.Add(tracking);
            return todayTours;
        }
        
        public List<DateTime> GetAvailableDatesForTour(int tourId)
        {
            List<DateTime> availableDates = new List<DateTime>();
            List<TourTracking> trackings = GetAll().Where(r => r.TourId == tourId).ToList();
            foreach (TourTracking tracking in trackings)
            {
                if (tracking.GetStartVisitorCount() < tracking.MaxVisitorCount)
                {
                    availableDates.Add(tracking.StartDateTime);
                }
            }
            return availableDates;
        }
        
        public List<TourTracking> GetAllByTourId(int tourId)
        {
            _trackings = _serializer.FromCSV(FilePath);
            return _trackings.FindAll(u => u.TourId == tourId);
        }        
        
        public TourTracking GetByTourIdAndDate(int tourId, DateTime dateTime)
        {
            _trackings = _serializer.FromCSV(FilePath);
            return _trackings.FirstOrDefault(r => r.TourId == tourId && r.StartDateTime.Date == dateTime.Date);
        }        
        
        

        public List<TourTracking> GetCancellableTours()
        {
            return _trackings.FindAll(tracking => tracking.StartDateTime > DateTime.Now.AddDays(2)).ToList();
        }

        public TourTracking Save(TourTracking tracking)
        {
            tracking.Id = NextId();
            _trackings.Add(tracking);
            _serializer.ToCSV(FilePath, _trackings);
            return tracking;
        }
        
        public TourTracking SaveEnded(TourTracking tracking)
        {
            _trackings = _serializer.FromCSV(EndedFilePath);
            tracking.Id = _trackings.Count < 1 ? 1 : _trackings.Max(r => r.Id) + 1;
            _trackings.Add(tracking);
            _serializer.ToCSV(EndedFilePath, _trackings);
            return tracking;
        }
        public int NextId()
        {
            _trackings = _serializer.FromCSV(FilePath);
            if (_trackings.Count < 1)
            {
                return 1;
            }
            return _trackings.Max(r => r.Id) + 1;
        }
        
      /*  public List<TourTracking> GetAllEnded()
        {
            var endedTrackings = GetAll();
            var trackings = endedTrackings
                .Where(tracking => !tracking.IsActive && tracking.StartDateTime < DateTime.Now)
                .ToList();
            return trackings;
        }
        
    /*    public TourTracking GetEndedById(int id)
        {
            _trackings = _serializer.FromCSV(EndedFilePath);
            return _trackings.FirstOrDefault(u => u.Id == id);
        }   
*/
        public List<TourTracking> GetAllEnded()
        {
            _trackings = _serializer.FromCSV(EndedFilePath);
            return _trackings;
        }

        public TourTracking GetEndedById(int id)
        {
            _trackings = _serializer.FromCSV(EndedFilePath);
            return _trackings.FirstOrDefault(u => u.Id == id);
        }

      
        public TourTracking GetMostVisitedTour()
        {
            _trackings = _serializer.FromCSV(EndedFilePath);
            if (_trackings == null || _trackings.Count == 0) return null;

            return _trackings.OrderByDescending(t => t.StartVisitorsIds.Count).FirstOrDefault();
        }

   
        public TourTracking GetMostVisitedTourByYear(DateTime selectedYear)
        {
            _trackings = _serializer.FromCSV(EndedFilePath)
                .Where(r => r.StartDateTime.Year == selectedYear.Year)
                .ToList();

            if (_trackings == null || _trackings.Count == 0) return null;

            return _trackings.OrderByDescending(t => t.StartVisitorsIds.Count).FirstOrDefault();
        }     
        
        public List<TourTracking> GetAllActive()
        {
            var activeTrackings = GetAll();
            var trackings = activeTrackings
                .Where(tracking => tracking.IsActive)
                .ToList();
            return trackings;
        }

        public List<int> GetVisitorsIds(int id, string keyPointName)
        {
            var ids = new List<int>();
            TourTracking found = GetById(id);
            if (found != null && found.KeyPoints != null)
            {
                var keyPoint = found.KeyPoints.FirstOrDefault(kp => kp.KeyPointName == keyPointName);
                if (keyPoint != null)
                {
                    ids = keyPoint.CheckedVisitorsIds;
                }
            }
            return ids;
        }
        public List<TourTracking> GetActiveByStartId(int touristId)
        {
            var activeTrackings = GetAllActive();
            var trackings = activeTrackings
                .Where(tracking => tracking.StartVisitorsIds.Contains(touristId))
                .ToList();
            return trackings;
        } 
        public string GetArrivalKeyPoint(int touristId, TourTracking tracking)
        {
            if (tracking == null || tracking.KeyPoints == null)
                return null;
            foreach (var keyPoint in tracking.KeyPoints)
            {
                if (keyPoint.CheckedVisitorsIds != null && keyPoint.CheckedVisitorsIds.Contains(touristId))
                {
                    return keyPoint.KeyPointName;
                }
            }
            return null;
        }
        public TourTracking MarkNextKeyPointVisited(int trackingId)
        {
            var tracking = GetById(trackingId);
            if (tracking == null) return null;

            var keyPoints = tracking.KeyPoints;
            var currentIndex = keyPoints.FindIndex(kp => kp.KeyPointName == tracking.CurrentKeyPointName);

            if (currentIndex < keyPoints.Count - 1)
            {
                // pomeramo na sledeću tačku
                tracking.CurrentKeyPointName = keyPoints[currentIndex + 1].KeyPointName;
                Update(tracking);
            }

            return tracking;
        }

        public TourTracking AddVisitorToTracking(int trackingId, int touristId)
        {
            var tracking = GetById(trackingId);
            if (tracking == null) return null;

            // dodajemo turista na trenutni key point
            var keyPoint = tracking.KeyPoints.FirstOrDefault(kp => kp.KeyPointName == tracking.CurrentKeyPointName);
            if (keyPoint != null && !keyPoint.CheckedVisitorsIds.Contains(touristId))
            {
                keyPoint.CheckedVisitorsIds.Add(touristId);
                Update(tracking);
            }

            return tracking;
        }

        public bool IsTourFinished(TourTracking tracking)
        {
            // tura je završena ako je poslednji key point već aktivan
            if (tracking == null || tracking.KeyPoints.Count == 0) return false;

            var lastKeyPoint = tracking.KeyPoints.Last();
            return tracking.CurrentKeyPointName == lastKeyPoint.KeyPointName;
        }
        
        public int GetAvailableSpots(TourTracking tracking)
        {
            if (tracking != null)
            {
                int availableSpots = tracking.MaxVisitorCount - tracking.GetStartVisitorCount();
                return availableSpots;
            }
            return 0;
        }        
public void Delete(TourTracking tracking)
        {
            _trackings = _serializer.FromCSV(FilePath);
            TourTracking found = _trackings.Find(r => r.Id == tracking.Id);
            _trackings.Remove(found);
            _serializer.ToCSV(FilePath, _trackings);
        }

        public TourTracking Update(TourTracking tracking)
        {
            _trackings = _serializer.FromCSV(FilePath);
            TourTracking current = _trackings.Find(r => r.Id == tracking.Id);
            int index = _trackings.IndexOf(current);
            _trackings.Remove(current);
            _trackings.Insert(index, tracking);
            _serializer.ToCSV(FilePath, _trackings);
            return tracking;
        }
        public TourTracking StartTour(int tourId, DateTime startDateTime, int maxVisitorCount, List<KeyPoint> keyPoints, string currentKeyPointName, List<int> startVisitorsIds)
        {
            if (startVisitorsIds == null || startVisitorsIds.Count < 1)
            {
                return null;
            }

            var tracking = new TourTracking(
                tourId,
                maxVisitorCount,
                true, // IsActive
                keyPoints,
                currentKeyPointName,
                startDateTime,
                startVisitorsIds
            );

            return Save(tracking);
        }

        public TourTracking EndTour(int trackingId)
        {
            var tracking = GetById(trackingId);
            if (tracking == null || !tracking.IsActive)
                return null;

            tracking = SaveEnded(tracking);
            tracking.IsActive = false;
            Update(tracking);
            
            return tracking;
        }
    }

    
}