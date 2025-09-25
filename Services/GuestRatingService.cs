using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class GuestRatingService
{
    private readonly IGuestRatingRepository _guestRatingRepo;
    private readonly IOwnerRatingRepository _ownerRatingRepo;
    private readonly IAccommodationRepository  _accommodationRepo;
    private readonly IReservationRepository _reservationRepo;
    private readonly IUserRepository _userRepo;
    
    public GuestRatingService()
    {
        _guestRatingRepo = Injector.CreateInstance<IGuestRatingRepository>();
        _ownerRatingRepo = Injector.CreateInstance<IOwnerRatingRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
        _userRepo = Injector.CreateInstance<IUserRepository>();
    }

    public GuestRating GetGuestRatingById(int id)
    {
        return _guestRatingRepo.GetById(id);
    }

    public void Save(GuestRating guestRating)
    {
        _guestRatingRepo.Save(guestRating);
    }

    public List<GuestRating> GetAll()
    {
        return _guestRatingRepo.GetAll();
    }

    public List<GuestRating> GetAllForGuest(int guestId)
    {
        return _guestRatingRepo.GetAllForGuest(guestId);
    }

    public int GetNextId()
    {
        return _guestRatingRepo.GetNextId();
    }
    
    public List<GuestRatingDto> GetRatingsForProfile(int guestId)
    {
        var ratings = _guestRatingRepo.GetAllForGuest(guestId);
        var ownerRatings = _ownerRatingRepo.GetAllForGuest(guestId);

        return ratings
            .Where(r => ownerRatings.Any(or => or.OwnerId == r.OwnerId))
            .Select(r =>
            {
                var accommodation = _accommodationRepo.GetById(r.AccommodationId);
                var owner = _userRepo.GetById(r.OwnerId);
                var reservation = _reservationRepo.GetById(r.ReservationId);

                return new GuestRatingDto
                {
                    AccommodationName = accommodation?.Name ?? "Unknown",
                    OwnerName = owner?.Username ?? "Unknown",
                    Cleanliness = r.Cleanliness,
                    AdherenceToRules = r.Rules,
                    Comment = r.Comment,
                    CreationTime = r.CreationTime,
                    CheckInDate = reservation.CheckInDate,
                    CheckOutDate = reservation.CheckOutDate,
                };
            })
            .ToList();
    }
    
    public bool HasOwnerRatedGuest(int ownerId, int guestId)
    {
        var allRatings = _guestRatingRepo.GetAll(); // dobija sve ocene
        return allRatings.Any(r => r.OwnerId == ownerId && r.GuestId == guestId);
    }

    public int AddNewGuestRating(GuestRating guestRating)
    {
        _guestRatingRepo.Add(guestRating);
        return guestRating.Id;
    }
}