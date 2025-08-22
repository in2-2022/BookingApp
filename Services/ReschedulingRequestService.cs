using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class ReschedulingRequestService
{
    private readonly IReschedulingRequestRepository _reschedulingRequestRepo;
    private readonly IAccommodationRepository _accommodationRepo;
    private readonly ReservationService _reservationService;
    private readonly GuestNotificationService _guestNotificationService;

    public ReschedulingRequestService()
    {
        _reschedulingRequestRepo = Injector.CreateInstance<IReschedulingRequestRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
        _reservationService = new ReservationService();
        _guestNotificationService = new GuestNotificationService();
    }

    public int GetNextId()
    {
        return _reschedulingRequestRepo.GetNextId();
    }
    
    public ReschedulingRequest GetById(int id)
    {
        return _reschedulingRequestRepo.GetById(id);
    }
    
    public List<ReschedulingRequest> GetAll()
    {
        return _reschedulingRequestRepo.GetAll();
    }

    public void SubmitRequest(ReschedulingRequest request)
    {
        _reschedulingRequestRepo.Save(request);
    }
    
    public void UpdateComment(int requestId, string newComment) //za vlasnika
    {
        _reschedulingRequestRepo.UpdateComment(requestId, newComment);
    }
    
    public List<ReschedulingRequest> FindByStatus(ReschedulingRequest.StatusType status)
    {
        return _reschedulingRequestRepo.FindByStatus(status);
    }
    
    public List<ReschedulingRequest> GetRequestsByGuestId(int guestId)
    {
        return _reschedulingRequestRepo.GetAllForGuest(guestId);
    }
    

    public List<GuestReschedulingRequestDto> GetAllRequestsForGuestView(int guestId)   //za prikaz svih zahteva(my requests page kod gosta)
    {
        var requests = _reschedulingRequestRepo.GetAllForGuest(guestId);
        
        return requests.Select(r =>  new GuestReschedulingRequestDto
        {
            AccommodationName = (_accommodationRepo.GetById(r.AccommodationId)).Name,
            RequestedDates = $"{r.NewStartDate:yyyy-MM-dd} - {r.NewEndDate:yyyy-MM-dd}",
            Status = r.Status.ToString(),
            OwnersComment = r.OwnersComment,
            CreatedAt = $"{r.SentAt: yyy-MM-dd}"
            
        }).ToList();
    }
    
    public List<ReschedulingRequest> GetRequestsForOwner(int ownerId)
    {
        return _reschedulingRequestRepo.GetAllForOwner(ownerId);
    }
    
    public List<ReschedulingRequest> GetPendingRequestsForOwner(int ownerId)  //za vlasnika
    {
        return _reschedulingRequestRepo
            .GetAllForOwner(ownerId)
            .Where(r => r.Status == ReschedulingRequest.StatusType.OnHold)
            .ToList();
    }
    
    public void AcceptRequest(ReschedulingRequest request)  //vlasnik
    {
        var reservation = _reservationService.GetReservationById(request.ReservationId);
        if (reservation != null)
        {
            _reservationService.UpdateReservedDates(
                reservation.Id,
                request.NewStartDate,
                request.NewEndDate
            );
            _reschedulingRequestRepo.UpdateStatusAccept(request.Id);
            
            //gost dobija notifikaciju kada vlasnik odobri zahtev
            var accommodation = _accommodationRepo.GetById(request.AccommodationId);
            _guestNotificationService.CreateNotification(
                request.GuestId,
                request.Id,
                $"Your request for date change for '{(accommodation.Name)}' " +
                $"({request.NewStartDate:yyyy-MM-dd} - {request.NewEndDate:yyyy-MM-dd}) has been CONFIRMED."
                );
        }
    }
        
    public void DeclineRequest(ReschedulingRequest request, string requestComment)  //vlasnik
    {
        _reschedulingRequestRepo.UpdateStatusDecline(request.Id, requestComment);
        
        //gost dobija notifikaciju kada vlasnik odbije zahtev
        var accommodation = _accommodationRepo.GetById(request.AccommodationId);
        _guestNotificationService.CreateNotification(
            request.GuestId,
            request.Id,
            $"Your request for date change for '{accommodation.Name}' " +
            $"({request.NewStartDate:yyyy-MM-dd} - {request.NewEndDate:yyyy-MM-dd}) has been DENIED."
        );
    }
    
    

}