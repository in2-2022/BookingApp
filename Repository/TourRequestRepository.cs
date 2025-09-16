using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class TourRequestRepository : ITourRequestRepository
{
    private const string FilePath = "../../../Resources/Data/tour-requests.csv";
        private readonly Serializer<TourRequest> _serializer;

        private List<TourRequest> _tourRequests;

        public TourRequestRepository()
        {
            _serializer = new Serializer<TourRequest>();
            _tourRequests = _serializer.FromCSV(FilePath);
        }

        public List<TourRequest> GetAll()
        {
            _tourRequests = _serializer.FromCSV(FilePath);
            return _tourRequests;
        }

        public TourRequest GetById(int id)
        {
            _tourRequests = _serializer.FromCSV(FilePath);
            return _tourRequests.FirstOrDefault(r => r.Id == id);
        }

        public List<TourRequest> GetByTouristId(int touristId)
        {
            _tourRequests = _serializer.FromCSV(FilePath);
            return _tourRequests.Where(r => r.TouristId == touristId).ToList();
        }

        public List<TourRequest> GetByStatus(TourRequestStatus status)
        {
            _tourRequests = _serializer.FromCSV(FilePath);
            return _tourRequests.Where(r => r.Status == status).ToList();
        }

        public void Add(TourRequest request)
        {
            request.Id = 0;
            if (_tourRequests.Count > 0)
                request.Id = _tourRequests.Last().Id + 1;
            _tourRequests.Add(request);
            _serializer.ToCSV(FilePath, _tourRequests);
        }

        public void Update(TourRequest request)
        {
            var existing = GetById(request.Id);
            if (existing != null)
            {
                _tourRequests.Remove(existing);
                _tourRequests.Add(request);
                _serializer.ToCSV(FilePath, _tourRequests);
            }
        }

        public void Delete(TourRequest request)
        {
            if (request != null)
            {
                _tourRequests.Remove(request);
                _serializer.ToCSV(FilePath, _tourRequests);
            }
        }
}