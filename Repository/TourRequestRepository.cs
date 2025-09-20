using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class TourRequestRepository : ITourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/tour-requests.csv";

        private readonly Serializer<TourRequest> _serializer;

        private List<TourRequest> _requests;

        public TourRequestRepository()
        {
            _serializer = new Serializer<TourRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<TourRequest> GetAll()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests;
        }

        public TourRequest GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Find(request => request.Id == id);
        }

        public List<TourRequest> GetAllApprovable()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.Status == TourRequestStatus.OnHold);
        }

        public List<TourRequest> GetAllByLocation(string location)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.Location.ToString().Contains(location));
        }

        public List<TourRequest> GetAllByLanguage(int language)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.Language.Equals(language));
        }
        public List<TourRequest> GetAllByNumberOfTourists(int numberofTourists)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.Tourists.Count() < numberofTourists);
        }

        public List<TourRequest> GetAllByDate(DateTime first, DateTime last)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.EarliestDate < last || request.LatestDate > first);
        }

        public List<TourRequest> GetAllByUserId(int userId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.UserId == userId);
        }
        public List<TourRequest> GetAllByYear(int year)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(request => request.EarliestDate.Year == year || request.LatestDate.Year == year);
        }

        public void Approve(int id)
        {
            _requests.Find(request => request.Id == id).Status = TourRequestStatus.Approved;
            _serializer.ToCSV(FilePath, _requests);

        }

        public void PutOnHold(int id)
        {
            _requests.Find(request => request.Id == id).Status = TourRequestStatus.OnHold;
            _serializer.ToCSV(FilePath, _requests);
        }

        public void Invalidate(int id)
        {
            _requests.Find(request => request.Id == id).Status = TourRequestStatus.Invalid;
            _serializer.ToCSV(FilePath, _requests);
        }

        public TourRequest Save(TourRequest request)
        {
            request.Id = NextId();
            _requests = _serializer.FromCSV(FilePath);
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public int NextId()
        {
            _requests = _serializer.FromCSV(FilePath);
            if (_requests.Count < 1)
            {
                return 1;
            }
            return _requests.Max(r => r.Id) + 1;
        }

        public List<DateTime> GetAllApprovedDates()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FindAll(x => x.Status == TourRequestStatus.Approved).Select(x => x.ChosenDate).ToList();
        }

    }
}
