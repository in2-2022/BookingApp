using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ManageRequestService 
    {
        private readonly IManageRequestRepository _manageRequestRepository;
        private readonly ReservationService _reservationService;

        public ManageRequestService()
        {
            _manageRequestRepository = Injector.CreateInstance<IManageRequestRepository>();
            _reservationService = new ReservationService();
        }

        public List<ManageRequest> GetAll()
        {
            return _manageRequestRepository.GetAll();
        }

        public ManageRequest GetByManageRequestId(int id)
        {
            return _manageRequestRepository.GetById(id);
        }

        public void AddManageRequest(ManageRequest newManageRequest)
        {
            _manageRequestRepository.AddManageRequest(newManageRequest);
        }

        /*public void AddManageRequestWithId(ManageRequest newManageRequest)
        {
            _manageRequestRepository.AddManageRequestWithId(newManageRequest);
        }*/

        public void UpdateComment(int requestId, string newComment)
        {
            _manageRequestRepository.UpdateComment(requestId, newComment);
        }

        public List<ManageRequest> FindManageRequestsByStatus(ManageRequest.StatusType status)
        {
            return _manageRequestRepository.FindManageRequestsByStatus(status);
        }

        public List<ManageRequest> GetRequestsByGuestId(int guestId)
        {
            return _manageRequestRepository.GetRequestsByGuestId(guestId);
        }

        public int GetLastManageRequestId()
        {
            return _manageRequestRepository.GetLastManageRequestId();
        }
        
        public List<ManageRequest> GetPendingRequestsForOwner(int ownerId)
        {
            return _manageRequestRepository.GetAll()
                .Where(r => /*r.Status == ManageRequest.StatusType.OnHold &&*/ r.OwnerId == ownerId)
                .ToList<ManageRequest>();
        }
        
        public void AcceptRequest(ManageRequest request)
        {
            var reservation = _reservationService.GetReservationById(request.ReservationId);
            if (reservation != null)
            {
                _reservationService.UpdateReservedDates(
                    reservation.Id,
                    request.NewStartDate,
                    request.NewEndDate
                );
                _manageRequestRepository.UpdateStatusAccept(request.Id);
            }
        }
        
        public void DeclineRequest(ManageRequest request, string requestComment)
        {
            _manageRequestRepository.UpdateStatusDecline(request.Id, requestComment);
        }
    }
}
