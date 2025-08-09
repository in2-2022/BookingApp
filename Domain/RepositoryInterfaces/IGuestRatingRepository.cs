using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IGuestRatingRepository
{
    void Save(GuestRating rating);
    List<GuestRating> GetAll();
    List<GuestRating> GetAllForGuest(int guestId);
    int GetNextId();
    
    bool HasOwnerRatedGuest(int ownerId, int guestId);
}