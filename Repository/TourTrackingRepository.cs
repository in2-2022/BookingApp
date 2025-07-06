using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Model;

namespace BookingApp.Repository
{
    public class TourTrackingRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_tracking.csv";
        private readonly Serializer<TourTracking> _serializer;
        private List<TourTracking> _trackings;
        private int _nextId;

        public TourTrackingRepository()
        {
            _serializer = new Serializer<TourTracking>();
            _trackings = _serializer.FromCSV(FilePath);
            _nextId = _trackings.Any() ? _trackings.Max(r => r.Id) + 1 : 1;
        }

        public List<TourTracking> GetAll()
        {
            return _trackings;
        }

    }
}