using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class TourRealizationRepository 
    {
        private const string FilePath = "../../../Resources/Data/tour-realizations.csv";
        private const string EndedFilePath = "../../../Resources/Data/ended-realizations.csv";
        private readonly Serializer<TourRealization> _serializer;
        private List<TourRealization> _realizations;

        public TourRealizationRepository()
        {
            _serializer = new Serializer<TourRealization>();
            _realizations = _serializer.FromCSV(FilePath);
        }

        public List<TourRealization> GetAll()
        {
            _realizations = _serializer.FromCSV(FilePath);
            foreach (TourRealization realization in _realizations)
            {
                realization.AvailableSpots = GetAvailableSpotsForAlternativeTour(realization.TourId, realization.StartDateTime);
            }
            return _realizations;
        }

        public TourRealization GetById(int id)
        {
            _realizations = _serializer.FromCSV(FilePath);
            return _realizations.FirstOrDefault(u => u.Id == id);
        }

        public List<TourRealization> GetByDate(DateTime date)
        {
            List<TourRealization> todayTours = new List<TourRealization>();
            _realizations = _serializer.FromCSV(FilePath);
            foreach (TourRealization realization in _realizations)
                if (realization.StartDateTime.Date == date.Date)
                    todayTours.Add(realization);
            return todayTours;
        }

        public List<TourRealization> GetAllRealizationsByTourId(int tourId)
        {
            _realizations = _serializer.FromCSV(FilePath);
            return _realizations.FindAll(u => u.TourId == tourId);
        }

        public TourRealization GetByTourIdAndDate(int tourId, DateTime dateTime)
        {
            _realizations = _serializer.FromCSV(FilePath);
            return _realizations.FirstOrDefault(r => r.TourId == tourId && r.StartDateTime.Date == dateTime.Date);
        }

        public List<DateTime> GetAvailableDatesForTour(int tourId)
        {
            List<DateTime> availableDates = new List<DateTime>();
            List<TourRealization> realizations = GetAll().Where(r => r.TourId == tourId).ToList();
            foreach (TourRealization realization in realizations)
            {
                if (realization.GetStartVisitorCount() < realization.MaxVisitorCount)
                {
                    availableDates.Add(realization.StartDateTime);
                }
            }
            return availableDates;
        }

        public List<TourRealization> GetCancellableTours()
        {
            return _realizations.FindAll(realization => realization.StartDateTime > DateTime.Now.AddDays(2)).ToList();
        }

        public TourRealization Save(TourRealization realization)
        {
            realization.Id = NextId();
            _realizations.Add(realization);
            _serializer.ToCSV(FilePath, _realizations);
            return realization;
        }

        public TourRealization SaveEnded(TourRealization realization)
        {
            _realizations = _serializer.FromCSV(EndedFilePath);
            realization.Id = _realizations.Count < 1 ? 1 : _realizations.Max(r => r.Id) + 1;
            _realizations.Add(realization);
            _serializer.ToCSV(EndedFilePath, _realizations);
            return realization;
        }

        public List<TourRealization> GetAllEnded()
        {
            var endedRealizations = GetAll();
            var realizations = endedRealizations
                .Where(realization => !realization.IsActive && realization.StartDateTime < DateTime.Now)
                .ToList();
            return realizations;
        }

        public TourRealization GetMostVisitedTour()
        {
            _realizations = _serializer.FromCSV(EndedFilePath);
            var MostVisitedTour = _realizations[0];
            foreach (var t in _realizations)
                if (t.StartVisitorsIds.Count > MostVisitedTour.StartVisitorsIds.Count)
                    MostVisitedTour = t;
            return MostVisitedTour;
        }

        public TourRealization GetMostVisitedTourByYear(DateTime selectedYear)
        {
            _realizations = _serializer.FromCSV(EndedFilePath).FindAll(r => r.StartDateTime.Year == selectedYear.Year);
            var MostVisitedTour = _realizations[0];
            foreach (var t in _realizations)
                if (t.StartVisitorsIds.Count > MostVisitedTour.StartVisitorsIds.Count)
                    MostVisitedTour = t;
            return MostVisitedTour;
        }

        public List<TourRealization> GetAllActive()
        {
            var activeRealizations = GetAll();
            var realizations = activeRealizations
                .Where(realization => realization.IsActive)
                .ToList();
            return realizations;
        }

        public List<TourRealization> GetEndedByTouristId(int touristId)
        {
            var endedRealizations = GetAllEnded();
            var realizations = endedRealizations
                .Where(realization => realization.KeyPoints.Any(kp => kp.CheckedVisitorsIds.Contains(touristId)))
                .ToList();
            return realizations;
        }

        public List<TourRealization> GetActiveByTouristId(int touristId)
        {
            var activeRealizations = GetAllActive();
            var realizations = activeRealizations
                .Where(realization => realization.KeyPoints.Any(kp => kp.CheckedVisitorsIds.Contains(touristId)))
                .ToList();
            return realizations;
        }

        public int GetAvailableSpotsForAlternativeTour(int tourId, DateTime date)
        {
            TourRealization alternativeRealization = GetByTourIdAndDate(tourId, date);
            return GetAvailableSpots(alternativeRealization);
        }

        public List<int> GetVisitorsIds(int id, string keyPointName)
        {
            var ids = new List<int>();
            TourRealization found = GetById(id);
            if (found != null && found.KeyPoints != null)
            {
                var keyPoint = found.KeyPoints.FirstOrDefault(kp => kp.Name == keyPointName);
                if (keyPoint != null)
                {
                    ids = keyPoint.CheckedVisitorsIds;
                }
            }
            return ids;
        }

        public TourRealization GetEndedById(int id)
        {
            _realizations = _serializer.FromCSV(EndedFilePath);
            return _realizations.FirstOrDefault(u => u.Id == id);
        }

        public List<TourRealization> GetActiveByStartId(int touristId)
        {
            var activeRealizations = GetAllActive();
            var realizations = activeRealizations
                .Where(realization => realization.StartVisitorsIds.Contains(touristId))
                .ToList();
            return realizations;
        }

        public string GetArrivalKeyPoint(int touristId, TourRealization realization)
        {
            if (realization == null || realization.KeyPoints == null)
                return null;
            foreach (var keyPoint in realization.KeyPoints)
            {
                if (keyPoint.CheckedVisitorsIds != null && keyPoint.CheckedVisitorsIds.Contains(touristId))
                {
                    return keyPoint.Name;
                }
            }
            return null;
        }

        public int GetAvailableSpots(TourRealization realization)
        {
            if (realization != null)
            {
                int availableSpots = realization.MaxVisitorCount - realization.GetStartVisitorCount();
                return availableSpots;
            }
            return 0;
        }

        public int NextId()
        {
            _realizations = _serializer.FromCSV(FilePath);
            if (_realizations.Count < 1)
            {
                return 1;
            }
            return _realizations.Max(r => r.Id) + 1;
        }

        public void Delete(TourRealization realization)
        {
            _realizations = _serializer.FromCSV(FilePath);
            TourRealization found = _realizations.Find(r => r.Id == realization.Id);
            _realizations.Remove(found);
            _serializer.ToCSV(FilePath, _realizations);
        }

        public TourRealization Update(TourRealization realization)
        {
            _realizations = _serializer.FromCSV(FilePath);
            TourRealization current = _realizations.Find(r => r.Id == realization.Id);
            int index = _realizations.IndexOf(current);
            _realizations.Remove(current);
            _realizations.Insert(index, realization);
            _serializer.ToCSV(FilePath, _realizations);
            return realization;
        }
        
        public void SaveAll(List<TourRealization> tourRealizations)
        {
            var lines = new List<string>();
            foreach (var tr in tourRealizations)
            {
                lines.Add(string.Join("|", tr.ToCSV()));
            }

            File.WriteAllLines(FilePath, lines);
        }
    }