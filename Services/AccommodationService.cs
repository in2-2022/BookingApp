using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;

namespace BookingApp.Services;

public class AccommodationService
{
    private readonly IAccommodationRepository _accommodationRepo;
    
    public AccommodationService()
    {
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();;
    }
    
    public List<Accommodation> GetAll()
    {
        return _accommodationRepo.GetAll();
    }
    
    public List<Accommodation> SearchAccommodation(string name, string country, string city, Accommodation.AccommodationType? type, int? numberOfGuests, int? numberOfDays)
    {
        var _accommodations = _accommodationRepo.GetAll();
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

    public Accommodation GetById(int id)
    {
        return _accommodationRepo.GetById(id);
    }

    public void AddAccommodation(Accommodation accommodation)
    {
        _accommodationRepo.Add(accommodation);
    }

    public int GetNextId()
    {
        return _accommodationRepo.NextId();
    }

    public string GetAccommodationNameById(int id)
    {
        var ac = _accommodationRepo.GetById(id);
        return ac != null ? ac.Name : string.Empty;
    }

    public int? GetOwnerByAccommodationId(int id)
    {
        return _accommodationRepo.GetOwnerByAccommodationId(id);
    }

    public List<int> GetOwnersByLocation(string city, string country)
    {
        return _accommodationRepo.GetOwnersByLocation(city,country);
    }
    
    public void CloseAccommodation(Accommodation accommodation)
    {
        if (accommodation == null) return;

        accommodation.IsDeleted = true;  // postavlja „obrisano“
        _accommodationRepo.Update(accommodation);  // čuva promenu u repozitorijumu
    }

    public List<Accommodation> GetByOwnerId(int ownerId)
    {
        return _accommodationRepo.GetAllByOwnerId(ownerId);
    }
}