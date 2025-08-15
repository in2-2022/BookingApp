using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface IManageRequestRepository
    {
        List<ManageRequest> GetAll();
        ManageRequest GetById(int id);
        void AddManageRequest(ManageRequest newManageRequest);
        void AddManageRequestWithId(ManageRequest newManageRequest);
        void UpdateComment(int requestId, string newComment);
        List<ManageRequest> FindManageRequestsByStatus(ManageRequest.StatusType status);
        void UpdateStatusAccept(int requestId);
        void UpdateStatusDecline(int requestId, string comment);
        public int GetLastManageRequestId();
        List<ManageRequest> GetRequestsByGuestId(int guestId);
    }
}