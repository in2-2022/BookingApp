using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IGuestReschedulingRequestRepository
{
    void Save(GuestReschedulingRequest request);
    List<GuestReschedulingRequest> GetAllForGuest(int guestId);
    List<GuestReschedulingRequest> GetAllForOwner(int ownerId);
    List<GuestReschedulingRequest> GetAll();
    int GetNextId();
}