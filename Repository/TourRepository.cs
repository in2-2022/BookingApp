using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourRepository : ITourRepository
    {
        private const string FilePath = "../../../Resources/Data/tours.csv";

        private readonly Serializer<Tour> _serializer;

    private readonly TourTrackingRepository _trackingRepository;

        private List<Tour> _tours;

        public TourRepository()
        {
            _serializer = new Serializer<Tour>();
            _tours = _serializer.FromCSV(FilePath);
        }

        public List<Tour> GetAll()
        {
            return _tours;
        }

        public List<Location> GetLocations()
        {
            return ExtractDistinctLocations(GetAll());
        }

        public List<Language> GetLanguages()
        {
            return ExtractDistinctLanguages(GetAll());
        }

        public Tour GetByName(string name)
        {
            ReloadTours();
            return _tours.FirstOrDefault(u => u.Name == name);
        }

        public Tour GetById(int id)
        {
            ReloadTours();
            return _tours.FirstOrDefault(u => u.Id == id);
        }

        public List<Tour> GetAlternativeTours(Location location, string name)
        {
            return FilterAlternativeTours(GetAll(), location, name);
        }

        public void AddTour(Tour tour)
        {
            tour.Id = 0;
            if (_tours.Count > 0)
                tour.Id = _tours.Last().Id + 1;
            _tours.Add(tour);
            _serializer.ToCSV(FilePath, _tours);
        }


        public List<Tour> SearchTours(
            string? city = null,
            string? country = null,
            double? maxDurationInHours = null,
            Language? language = null,
            int? requestedGroupSize = null)
        {
            return FilterTours(_tours, city, country, maxDurationInHours, language, requestedGroupSize);
        }

        public void Update(Tour updatedTour)
        {
            var index = _tours.FindIndex(t => t.Id == updatedTour.Id);
            if (index != -1)
            {
                _tours[index] = updatedTour;
                SaveTours();
            }
        }

        public void Close(int tourId)
        {
            var tour = _tours.FirstOrDefault(t => t.Id == tourId);
            if (tour != null)
            {
                //tour.IsClosed = true;  
                SaveTours();
            }
        }

        public List<Tour> GetToursByLocation(Location location)
        {
            return FilterToursByLocation(_tours, location);
        }

        // -------------------------
        // Private helperi
        // -------------------------

        private void ReloadTours()
        {
            _tours = _serializer.FromCSV(FilePath);
        }

        private void SaveTours()
        {
            _serializer.ToCSV(FilePath, _tours);
        }

        private List<Location> ExtractDistinctLocations(List<Tour> tours)
        {
            var locations = new List<Location>();
            foreach (var tour in tours)
                if (!locations.Contains(tour.Location))
                    locations.Add(tour.Location);
            return locations;
        }

        private List<Language> ExtractDistinctLanguages(List<Tour> tours)
        {
            var languages = new List<Language>();
            foreach (var tour in tours)
                if (!languages.Contains(tour.Language))
                    languages.Add(tour.Language);
            return languages;
        }

        private List<Tour> FilterAlternativeTours(List<Tour> tours, Location location, string name)
        {
            return tours.Where(t =>
                t.Location.Country.Equals(location.Country, StringComparison.OrdinalIgnoreCase) &&
                t.Location.City.Equals(location.City, StringComparison.OrdinalIgnoreCase) &&
                !t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        private List<Tour> FilterTours(
            List<Tour> tours,
            string? city,
            string? country,
            double? maxDurationInHours,
            Language? language,
            int? requestedGroupSize)
        {
            return tours.Where(t =>
                (string.IsNullOrWhiteSpace(city) || t.Location.City.Equals(city, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(country) || t.Location.Country.Equals(country, StringComparison.OrdinalIgnoreCase)) &&
                (!maxDurationInHours.HasValue || t.DurationInHours <= maxDurationInHours.Value) &&
                (!language.HasValue || t.Language == language.Value) &&
                (!requestedGroupSize.HasValue || requestedGroupSize.Value <= t.MaxNumberOfTourists)
            ).ToList();
        }

        private List<Tour> FilterToursByLocation(List<Tour> tours, Location location)
        {
            return tours.Where(t =>
                t.Location.City.Equals(location.City, StringComparison.OrdinalIgnoreCase) &&
                t.Location.Country.Equals(location.Country, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}

