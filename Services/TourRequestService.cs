using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;

namespace BookingApp.Services;

public class TourRequestService
{
    //private readonly TourRequestRepository _repository;
    private readonly ITourRequestRepository _repository;
    public TourRequestService()
    {
        //_repository = new TourRequestRepository();
        _repository = Injector.CreateInstance<ITourRequestRepository>();
    }

    public List<TourRequest> GetAll()
    {
        return _repository.GetAll();
    }

    public TourRequest GetById(int id)
    {
        return _repository.GetById(id);
    }

    public List<TourRequest> GetByTouristId(int touristId)
    {
        return _repository.GetByTouristId(touristId);
    }

    public List<TourRequest> GetByStatus(TourRequestStatus status)
    {
        return _repository.GetByStatus(status);
    }

    public void Create(TourRequest request)
    {
        _repository.Add(request);
    }

    public void Update(TourRequest request)
    {
        _repository.Update(request);
    }

    public void Delete(TourRequest request)
    {
        _repository.Delete(request);
    }

    public void ApproveRequest(int requestId)
    {
        var request = _repository.GetById(requestId);
        if (request != null)
        {
            request.Status = TourRequestStatus.Approved;
            _repository.Update(request);
        }
    }

    public void InvalidateRequest(int requestId)
    {
        var request = _repository.GetById(requestId);
        if (request != null)
        {
            request.Status = TourRequestStatus.Invalid;
            _repository.Update(request);
        }
    }
}