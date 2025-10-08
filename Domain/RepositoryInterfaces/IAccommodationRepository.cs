using System.Collections.Generic;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IAccommodationRepository
{
    List<Accommodation> GetAll();
    int NextId();
    void Add(Accommodation accommodation);
    Accommodation GetById(int id);
    Accommodation GetByOwnerId(int ownerId);
    int? GetOwnerByAccommodationId(int id);
    List<int> GetOwnersByLocation(string city, string country);
    List<Accommodation> GetAllByOwnerId(int ownerId);
    void Update(Accommodation accommodation);
}