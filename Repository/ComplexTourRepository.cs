using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class ComplexTourRequestRepository : IComplexTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/complex-tour-requests.csv";
        private readonly Serializer<ComplexTourRequest> _serializer;
        private List<ComplexTourRequest> _complexRequests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _complexRequests = _serializer.FromCSV(FilePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            return _complexRequests;
        }

        public ComplexTourRequest GetById(int id)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            return _complexRequests.FirstOrDefault(r => r.Id == id);
        }

        public List<ComplexTourRequest> GetByTouristId(int touristId)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            return _complexRequests.Where(r => r.TouristId == touristId).ToList();
        }

        public List<ComplexTourRequest> GetByStatus(TourRequestStatus status)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            return _complexRequests.Where(r => r.Status == status).ToList();
        }

        public void Add(ComplexTourRequest request)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            request.Id = 0;
            if (_complexRequests.Count > 0)
                request.Id = _complexRequests.Last().Id + 1;
            _complexRequests.Add(request);
            _serializer.ToCSV(FilePath, _complexRequests);
        }

        public void Update(ComplexTourRequest request)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            var existing = _complexRequests.FirstOrDefault(r => r.Id == request.Id);
            if (existing != null)
            {
                var index = _complexRequests.IndexOf(existing);
                _complexRequests[index] = request;
                _serializer.ToCSV(FilePath, _complexRequests);
            }
        }

        public void Delete(ComplexTourRequest request)
        {
            _complexRequests = _serializer.FromCSV(FilePath);
            var existing = _complexRequests.FirstOrDefault(r => r.Id == request.Id);
            if (existing != null)
            {
                _complexRequests.Remove(existing);
                _serializer.ToCSV(FilePath, _complexRequests);
            }
        }
    }
}