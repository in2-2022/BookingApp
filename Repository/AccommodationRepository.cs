using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using static BookingApp.Model.Accommodation;

namespace BookingApp.Repository
{
    public class AccommodationRepository: IAccommodationRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodation.csv";
        private List<Accommodation> _accommodations;
        private readonly Serializer<Accommodation> _serializer;

        public List<Accommodation> GetAll()
        {
            return _accommodations;
        }

        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(FilePath);
        }
        
        
        public int NextId()
        {
            return _accommodations.Count == 0 ? 1 : _accommodations[^1].Id + 1;
        }

        public Accommodation GetByOwnerId(int ownerId)
        {
            return _accommodations.FirstOrDefault(a => a.OwnerId == ownerId);
        }
        
        public void Add(Accommodation accommodation)
        {
            _accommodations.Add(accommodation);
            _serializer.ToCSV(FilePath, _accommodations);
            _accommodations = _serializer.FromCSV(FilePath);
        }
        
        public Accommodation GetById(int id)
        {
            return _accommodations.FirstOrDefault(a => a.Id == id);
        }

        public int? GetOwnerByAccommodationId(int ownerId)
        {
            var accommodation = _accommodations.FirstOrDefault(a => a.OwnerId == ownerId);
            if (accommodation == null)
                return null; // nema smeštaja za tog vlasnika
            return accommodation.Id;
        }
        
        public List<int> GetOwnersByLocation(string location)
        {
            var parts = location.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length != 2) return new List<int>(); // loš format

            var city = parts[0];
            var country = parts[1];

            return _accommodations
                .Where(a =>
                    string.Equals(a.City, city, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(a.Country, country, StringComparison.OrdinalIgnoreCase))
                .Select(a => a.OwnerId)
                .Distinct()
                .ToList();
        }


     }    

}

