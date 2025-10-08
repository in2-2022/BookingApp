using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class ComplexTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/complex-tour-requests.csv";
        private readonly Serializer<ComplexTourRequest> _serializer;
        private List<ComplexTourRequest> _requests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests;
        }

        public ComplexTourRequest GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public List<ComplexTourRequest> GetByTouristId(int touristId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.TouristId == touristId).ToList();
        }

        public void Add(ComplexTourRequest request)
        {
            request.Id = _requests.Count > 0 ? _requests.Last().Id + 1 : 1;
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
        }

        public void Update(ComplexTourRequest request)
        {
            var existing = GetById(request.Id);
            if (existing != null)
            {
                _requests.Remove(existing);
                _requests.Add(request);
                _serializer.ToCSV(FilePath, _requests);
            }
        }
    }
}