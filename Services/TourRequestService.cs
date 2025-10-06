using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using BookingApp.Services.Dtos;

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
    
    public List<TourRequest> GetAllForTourist(int touristId)
    {
        return _repository.GetByTouristId(touristId);
    }

    
    // ----------------- NOVO: STATISTIKA -----------------

        /*public TourRequestStatisticsDto GetStatistics(int touristId, int? year = null)
        {
            var requests = _repository.GetByTouristId(touristId);

            if (year != null)
                requests = requests.Where(r => r.StartDate.Year == year).ToList();

            if (!requests.Any())
                return new TourRequestStatisticsDto();

            return new TourRequestStatisticsDto
            {
                AcceptedPercentage = GetAcceptedPercentage(requests),
                RejectedPercentage = GetRejectedPercentage(requests),
                RequestsByLanguage = GetRequestsByLanguage(requests),
                RequestsByLocation = GetRequestsByLocation(requests),
                AveragePeoplePerAccepted = GetAveragePeoplePerAccepted(requests)
            };
        }*/
        
        public TourRequestStatisticsDto GetStatistics(int touristId, int? year = null)
        {
            var requests = _repository.GetByTouristId(touristId)
                //.Where(r => !r.IsComplex) // uključi ako postoji ovo polje
                .ToList();

            if (year.HasValue)
                requests = requests.Where(r => r.StartDate.Year == year.Value).ToList();

            if (!requests.Any())
                return new TourRequestStatisticsDto();

            return new TourRequestStatisticsDto
            {
                AcceptedPercentage = GetAcceptedPercentage(requests),
                RejectedPercentage = GetRejectedPercentage(requests),
                RequestsByLanguage = GetRequestsByLanguage(requests),
                RequestsByLocation = GetRequestsByLocation(requests),
                AveragePeoplePerAccepted = GetAveragePeoplePerAccepted(requests)
            };
        }


        private double GetAcceptedPercentage(List<TourRequest> requests)
        {
            if (requests.Count == 0) return 0;
            return (double)requests.Count(r => r.Status == TourRequestStatus.Approved) / requests.Count * 100;
        }

        private double GetRejectedPercentage(List<TourRequest> requests)
        {
            if (requests.Count == 0) return 0;
            return (double)requests.Count(r => r.Status == TourRequestStatus.Invalid) / requests.Count * 100;
        }

        private Dictionary<string, int> GetRequestsByLanguage(List<TourRequest> requests)
        {
            return requests.GroupBy(r => r.Language)
                           .ToDictionary(g => g.Key, g => g.Count());
        }

        private Dictionary<string, int> GetRequestsByLocation(List<TourRequest> requests)
        {
            return requests.GroupBy(r => r.City + ", " + r.Country)
                           .ToDictionary(g => g.Key, g => g.Count());
        }

        private double GetAveragePeoplePerAccepted(List<TourRequest> requests)
        {
            var accepted = requests.Where(r => r.Status == TourRequestStatus.Approved).ToList();
            if (!accepted.Any()) return 0;
            return accepted.Average(r => r.PeopleCount);
        }
    
    
}