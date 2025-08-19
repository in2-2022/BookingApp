using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class GuestReschedulingRequestRepository : IGuestReschedulingRequestRepository
{
    private readonly Serializer<GuestReschedulingRequest> _serializer;
    private const string FilePath = "../../../Resources/Data/guestReschedulingRequests.csv";
    private List<GuestReschedulingRequest> _reschedulingRequests;
    
    public GuestReschedulingRequestRepository()
    {
        _serializer = new Serializer<GuestReschedulingRequest>();
        _reschedulingRequests = _serializer.FromCSV(FilePath);
    }
    public void Save(GuestReschedulingRequest request)
    {
        _reschedulingRequests.Add(request);
        _serializer.ToCSV(FilePath, _reschedulingRequests);
    }

    public List<GuestReschedulingRequest> GetAllForGuest(int guestId)
    {
        return  _reschedulingRequests.Where(r => r.GuestId == guestId).ToList();
    }

    public List<GuestReschedulingRequest> GetAllForOwner(int ownerId)
    {
        return _reschedulingRequests.Where(r => r.OwnerId == ownerId).ToList();
    }

    public List<GuestReschedulingRequest> GetAll()
    {
        return _reschedulingRequests;
    }

    public int GetNextId()
    {
        if (_reschedulingRequests.Count == 0)
        {
            return 1;
        }
        return _reschedulingRequests.Max(r => r.Id) + 1;
    }
}