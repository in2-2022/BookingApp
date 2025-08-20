using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class ReschedulingRequestRepository : IReschedulingRequestRepository
{
    private readonly Serializer<ReschedulingRequest> _serializer;
    private const string FilePath = "../../../Resources/Data/reschedulingRequests.csv";
    private List<ReschedulingRequest> _reschedulingRequests;
    private int _lastRequestId;
    
    public ReschedulingRequestRepository()
    {
        _serializer = new Serializer<ReschedulingRequest>();
        _reschedulingRequests = _serializer.FromCSV(FilePath);
        _lastRequestId = (_reschedulingRequests.Count > 0) ? _reschedulingRequests.Max(r => r.Id) : 0;
    }
    public void Save(ReschedulingRequest request)
    {
        if (request.Id == 0) // ako nije vec dodeljen
        {
            request.Id = GetNextId();
        }
        _reschedulingRequests.Add(request);
        _serializer.ToCSV(FilePath, _reschedulingRequests);
    }

    public List<ReschedulingRequest> GetAllForGuest(int guestId)
    {
        return  _reschedulingRequests.Where(r => r.GuestId == guestId).ToList();
    }

    public List<ReschedulingRequest> GetAllForOwner(int ownerId)
    {
        return _reschedulingRequests.Where(r => r.OwnerId == ownerId).ToList();
    }

    public List<ReschedulingRequest> GetAll()
    {
        return _reschedulingRequests;
    }
    
    public ReschedulingRequest GetById(int id)
    {
        _reschedulingRequests = _serializer.FromCSV(FilePath);
        return _reschedulingRequests.FirstOrDefault(r => r.Id == id);
    }

    public int GetNextId()
    {
        return ++_lastRequestId;
    }
    
    public List<ReschedulingRequest> FindByStatus(ReschedulingRequest.StatusType status)
    {
        return _reschedulingRequests
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.Id)
            .ToList();
    }
    
    public void UpdateStatusAccept(int requestId)
    {
        ReschedulingRequest requestToUpdate = _reschedulingRequests.FirstOrDefault(r => r.Id == requestId);
        if (requestToUpdate != null)
        {
            requestToUpdate.Status = ReschedulingRequest.StatusType.Accepted;
                
            _serializer.ToCSV(FilePath, _reschedulingRequests);
        }
    }
        
        
    public void UpdateStatusDecline(int requestId, string comment)
    {
        var requestToUpdate = _reschedulingRequests.FirstOrDefault(r => r.Id == requestId);
        if (requestToUpdate != null)
        {
            requestToUpdate.Status = ReschedulingRequest.StatusType.Declined;
            requestToUpdate.OwnersComment = comment;
            _serializer.ToCSV(FilePath, _reschedulingRequests);
        }
    }
    
    public void UpdateComment(int requestId, string newComment)
    {
        var request = _reschedulingRequests.FirstOrDefault(r => r.Id == requestId);
        if (request != null)
        {
            request.OwnersComment = newComment;
            _serializer.ToCSV(FilePath, _reschedulingRequests);
        }
    }
}