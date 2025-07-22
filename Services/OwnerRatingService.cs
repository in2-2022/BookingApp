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

    public OwnerRatingService()
    {
        _ownerRatingRepo = Injector.CreateInstance<IOwnerRatingRepository>();
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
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