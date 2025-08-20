using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class OwnerRatingService
{
    private readonly IOwnerRatingRepository _ownerRatingRepo;
    private readonly IReservationRepository _reservationRepo;
    private readonly IAccommodationRepository _accommodationRepo;
    private readonly IGuestRatingRepository _guestRatingRepo;
    private readonly GuestRatingService _guestRatingService;

    public OwnerRatingService()
    {
        _ownerRatingRepo = Injector.CreateInstance<IOwnerRatingRepository>();
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
        _guestRatingRepo = Injector.CreateInstance<IGuestRatingRepository>();
        _guestRatingService = new GuestRatingService();
    }
    
    public List<OwnerRating> GetGuestFeedbackForOwner(int ownerId)
    {
        var allOwnerRatings = _ownerRatingRepo.GetAllForOwner(ownerId);
        var filteredRatings = new List<OwnerRating>();

        foreach (var rating in allOwnerRatings)
        {
            if (_guestRatingService.HasOwnerRatedGuest(ownerId, rating.GuestId))
            {
                filteredRatings.Add(rating);
            }
        }

        return filteredRatings;
    }
    

    public void SubmitRating(OwnerRating rating)
    {
        _ownerRatingRepo.Save(rating);
    }

    public int GetNextId()
    {
        return _ownerRatingRepo.GetNextId();
    }
    
    //da li je gost vec ocenio smestaj
    public bool HasGuestAlreadyRated(int reservationId, int guestId)
    {
        return GetAll().Any(r => r.ReservationId == reservationId && r.GuestId == guestId);
    }

    public List<OwnerRating> GetAll()
    {
        return _ownerRatingRepo.GetAll();
    }
}