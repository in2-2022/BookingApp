using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IOwnerRatingRepository
{
    void Save(OwnerRating rating);
    List<OwnerRating> GetAll();
    List<OwnerRating> GetAllForOwner(int ownerId);
    List<OwnerRating> GetAllForGuest(int guestId);
    int GetNextId();
    List<OwnerRating> GetByOwnerId(int ownerId);
}