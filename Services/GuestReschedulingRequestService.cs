using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class GuestReschedulingRequestService
{
    private readonly IGuestReschedulingRequestRepository _guestReschedulingRequestRepo;
    private readonly IAccommodationRepository _accommodationRepo;

    public GuestReschedulingRequestService()
    {
        _guestReschedulingRequestRepo = Injector.CreateInstance<IGuestReschedulingRequestRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
    }

    public int GetNextId()
    {
        return _guestReschedulingRequestRepo.GetNextId();
    }

    public void SubmitRequest(GuestReschedulingRequest request)
    {
        _guestReschedulingRequestRepo.Save(request);
    }

    public List<GuestReschedulingRequestDto> GetAllRequestsForGuest(int guestId)
    {
        var requests = _guestReschedulingRequestRepo.GetAllForGuest(guestId);
        
        return requests.Select(r =>  new GuestReschedulingRequestDto
        {
            AccommodationName = (_accommodationRepo.GetById(r.AccommodationId)).Name,
            RequestedDates = $"{r.NewStartDate:yyyy-MM-dd} - {r.NewEndDate:yyyy-MM-dd}",
            Status = r.Status.ToString(),
            OwnersComment = r.OwnersComment,
            CreatedAt = $"{r.SentAt: yyy-MM-dd}"
            
        }).ToList();
    }
}