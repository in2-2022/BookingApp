using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IReschedulingRequestRepository
{
    void Save(ReschedulingRequest request);
    List<ReschedulingRequest> GetAllForGuest(int guestId);
    List<ReschedulingRequest> GetAllForOwner(int ownerId);
    List<ReschedulingRequest> GetAll();
    int GetNextId();
    ReschedulingRequest GetById(int id);
    List<ReschedulingRequest> FindByStatus(ReschedulingRequest.StatusType status);
    public void UpdateStatusAccept(int requestId);
    public void UpdateStatusDecline(int requestId, string comment);
    public void UpdateComment(int requestId, string newComment);
}