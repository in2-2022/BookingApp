using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourRepository
    {
        private const string FilePath = "../../../Resources/Data/tours.csv";

        private readonly Serializer<Tour> _serializer;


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
            List<Location> locations = new List<Location>();

            List<Tour> allTours = GetAll();

            foreach (Tour tour in allTours)
            {
                if (!locations.Contains(tour.Location))
                {
                    locations.Add(tour.Location);
                }
            }

            return locations;
        }

        public List<Language> GetLanguages()
        {
            List<Language> languages = new List<Language>();

            List<Tour> allTours = GetAll();

            foreach (Tour tour in allTours)
            {
                if (!languages.Contains(tour.Language))
                {
                    languages.Add(tour.Language);
                }
            }

            return languages;
        }

        public Tour GetByName(string name)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.FirstOrDefault(u => u.Name == name);
        }

        public Tour GetById(int id)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.FirstOrDefault(u => u.Id == id);
        }

        public List<Tour> GetAlternativeTours(Location location, String name)
        {
            List<Tour> alternativeTours = new List<Tour>();

            List<Tour> allTours = GetAll();

            foreach (Tour tour in allTours)
            {
                if (tour.Location.Country.Equals(location.Country) && tour.Location.City.Equals(location.City) &&
                    !tour.Name.Equals(name))
                {
                    alternativeTours.Add(tour);
                }
            }

            return alternativeTours;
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
            return _tours.Where(t =>
                (string.IsNullOrWhiteSpace(city) || t.Location.City.Equals(city, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(country) || t.Location.Country.Equals(country, StringComparison.OrdinalIgnoreCase)) &&
                (!maxDurationInHours.HasValue || t.DurationInHours <= maxDurationInHours.Value) &&
                (!language.HasValue || t.Language == language.Value) &&
                (!requestedGroupSize.HasValue || requestedGroupSize.Value <= t.MaxNumberOfTourists)
            ).ToList();
        }
        
        public void Update(Tour updatedTour)
        {
            var index = _tours.FindIndex(t => t.Id == updatedTour.Id);
            if (index != -1)
            {
                _tours[index] = updatedTour;
                _serializer.ToCSV(FilePath, _tours);
            }
        }
        
        public void Close(int tourId)
        {
            var tour = _tours.FirstOrDefault(t => t.Id == tourId);
            if (tour != null)
            {
                //tour.IsClosed = true;  // pretpostavka da Tour ima IsClosed
                _serializer.ToCSV(FilePath, _tours);
            }
        }
        
        public List<Tour> GetToursByLocation(Location location)
        {
            return _tours.Where(t =>
                t.Location.City.Equals(location.City, StringComparison.OrdinalIgnoreCase) &&
                t.Location.Country.Equals(location.Country, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}
