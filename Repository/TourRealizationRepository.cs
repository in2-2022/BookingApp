using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class TourRealizationRepository : ITourRealizationRepository
    {
        private const string FilePath = "../../../Resources/Data/tour-realizations.csv";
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
        
        public TourRealization GetByTourIdAndDate(int tourId, DateTime dateTime)
        {
            _realizations = _serializer.FromCSV(FilePath);
            return _realizations.FirstOrDefault(r => r.TourId == tourId && r.StartDateTime.Date == dateTime.Date);
        }
       

        public int GetAvailableSpotsForAlternativeTour(int tourId, DateTime date)
        {
            TourRealization alternativeRealization = GetByTourIdAndDate(tourId, date);
            return GetAvailableSpots(alternativeRealization);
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