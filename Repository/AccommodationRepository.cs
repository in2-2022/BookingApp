using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using static BookingApp.Model.Accommodation;

namespace BookingApp.Repository
{
    public class AccommodationRepository
    {
        private const string FilePath = "Resources/Data/accommodation.csv";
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


        public List<Accommodation> SearchAccommodation(string name, string country, string city, AccommodationType? type, int? numberOfGuests, int? numberOfDays)
        {
            var filteredAccommodation = _accommodations.FindAll(acc =>
            {
                bool nameMatch = string.IsNullOrEmpty(name) || acc.Name.ToLower().Contains(name.ToLower());
                bool countryMatch = string.IsNullOrEmpty(country) || acc.Country.ToLower().Contains(country.ToLower());
                bool cityMatch = string.IsNullOrEmpty(city) || acc.City.ToLower().Contains(city.ToLower());
                bool typeMatch = !type.HasValue || acc.Type == type.Value;
                bool guestsMatch = !numberOfGuests.HasValue || acc.MaxGuestsNumber >= numberOfGuests;
                bool daysMatch = !numberOfDays.HasValue || acc.MinReservationDays <= numberOfDays;

                return nameMatch && countryMatch && cityMatch && typeMatch && guestsMatch && daysMatch;
            }).ToList();

            return filteredAccommodation;
        }
        
        public int NextId()
        {
            return _accommodations.Count == 0 ? 1 : _accommodations[^1].Id + 1;
        }
        
        public void Add(Accommodation accommodation)
        {
            _accommodations.Add(accommodation);
            _serializer.ToCSV(FilePath, _accommodations);
        }

     }    

}

