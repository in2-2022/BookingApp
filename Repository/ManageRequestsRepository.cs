using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class ManageRequestRepository : IManageRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/manageRequest.csv";

        private readonly Serializer<ManageRequest> _serializer;

        private List<ManageRequest> _manageRequests;

        private int _lastManageRequestId;

        public ManageRequestRepository()
        {
            _serializer = new Serializer<ManageRequest>();
            _manageRequests = _serializer.FromCSV(FilePath);
            _lastManageRequestId = (_manageRequests.Count > 0) ? _manageRequests.Max(r => r.Id) : 0;
        }

        public List<ManageRequest> GetAll()
        {
            return _manageRequests;
        }

        public ManageRequest GetById(int id)
        {
            _manageRequests = _serializer.FromCSV(FilePath);
            return _manageRequests.FirstOrDefault(r => r.Id == id);
        }

        public void AddManageRequest(ManageRequest newManageRequest)
        {
            newManageRequest.Id = GetLastManageRequestId();
            _manageRequests.Add(newManageRequest);
            _serializer.ToCSV(FilePath, _manageRequests);
        }

        public void AddManageRequestWithId(ManageRequest newManageRequest)
        {
            newManageRequest.Id = GetLastManageRequestId();
            _manageRequests.Add(newManageRequest);
            _serializer.ToCSV(FilePath, _manageRequests);
        }

        public int GetLastManageRequestId()
        {
            return ++_lastManageRequestId;
        }

        public List<ManageRequest> FindManageRequestsByStatus(ManageRequest.StatusType status)
        {
            _manageRequests = _serializer.FromCSV(FilePath);
            return _manageRequests.Where(r => r.Status == status)
                                .OrderByDescending(r => r.Id)
                                .ToList();
        }
        public void UpdateStatusAccept(int requestId)
        {
            ManageRequest requestToUpdate = _manageRequests.FirstOrDefault(r => r.Id == requestId);
            if (requestToUpdate != null)
            {
                requestToUpdate.Status = ManageRequest.StatusType.Accept;
                
                _serializer.ToCSV(FilePath, _manageRequests);
            }
        }
        
        
        public void UpdateStatusDecline(int requestId, string comment)
        {
            var requestToUpdate = _manageRequests.FirstOrDefault(r => r.Id == requestId);
            if (requestToUpdate != null)
            {
                requestToUpdate.Status = ManageRequest.StatusType.Decline;
                requestToUpdate.Comment = comment;
                _serializer.ToCSV(FilePath, _manageRequests);
            }
        }

        public void UpdateComment(int requestId, string newComment)
        {

            ManageRequest requestToUpdate = _manageRequests.FirstOrDefault(r => r.Id == requestId);
            requestToUpdate.Comment = newComment;
           _serializer.ToCSV(FilePath, _manageRequests);

        }

        public List<ManageRequest> GetRequestsByGuestId(int guestId)
        {
            _manageRequests = _serializer.FromCSV(FilePath);
            return _manageRequests.Where(r => r.GuestId == guestId).ToList();
        }
    }
}
