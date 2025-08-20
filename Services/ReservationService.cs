using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class ReservationService
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IAccommodationRepository _accommodationRepo;
    private readonly IOwnerRatingRepository _ownerRatingRepo;

    public ReservationService()
    {
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
        _accommodationRepo = Injector.CreateInstance<IAccommodationRepository>();
        _ownerRatingRepo = Injector.CreateInstance<IOwnerRatingRepository>();
    }
    
    public Reservation GetReservationById(int id)
    {
        return _reservationRepo.GetById(id);
    }

    public void CreateReservation(Reservation reservation)
    {
        _reservationRepo.Save(reservation);
    }

    public List<Reservation> GetByGuestId(int guestId)
    {
        return _reservationRepo.GetByGuestId(guestId);
    }


    public int GetNextId()
    {
        return _reservationRepo.GetNextId();
    }
    
    // Proveri da li je zadati opseg slobodan (nema preklapanja sa postojećim rezervacijama)
    private bool IsDateRangeAvailable(int accommodationId, DateTime startDate, int nights)
    {
        var endDate = startDate.AddDays(nights);

        var reservations = _reservationRepo.GetReservationsForAccommodation(accommodationId);

        foreach (var res in reservations)
        {
            var resStart = res.CheckInDate;
            var resEnd = res.CheckOutDate;

            // Provera preklapanja
            // Ako postoji preklapanje, onda nije slobodno
            if (startDate < resEnd && endDate > resStart)
            {
                return false;
            }
        }
        return true;
    }
    
    
    public List<ReservationDto> GetReservationsForGuest(int guestId)
    {
        var reservations = _reservationRepo.GetByGuestId(guestId);

        return reservations.Select(r =>
        {
            var accommodation = _accommodationRepo.GetById(r.AccommodationId);
            var ownerRatingService = new OwnerRatingService();
            
            bool canBeRated = DateTime.Now <= r.CheckOutDate.AddDays(5) && DateTime.Now >= r.CheckOutDate
                            && !ownerRatingService.HasGuestAlreadyRated(r.Id, r.GuestId);

            bool canBeRescheduled = DateTime.Now <= r.CheckInDate;

            return new ReservationDto
            {
                ReservationId = r.Id,
                AccommodationName = accommodation?.Name ?? "Unknown",
                NumberOfNights = r.NumberOfNights,
                CheckInDate = r.CheckInDate,
                CanBeRated = canBeRated,
                CanBeRescheduled = canBeRescheduled
            };
        }).ToList();
    }

    
    
    // Pronađi dostupne početne datume unutar opsega (from-to) za zadati broj noći
    public List<DateTime> FindAvailableStartDates(int accommodationId, DateTime from, DateTime to, int nights)
    {
        List<DateTime> availableDates = new List<DateTime>();

        // Prolazimo kroz svaki dan od from do (to - nights + 1)
        DateTime current = from;

        // zadnji dan kada može početi rezervacija je to - nights
        var lastPossibleStart = to.AddDays(-nights + 1);

        while (current <= lastPossibleStart)
        {
            if (IsDateRangeAvailable(accommodationId, current, nights))
            {
                availableDates.Add(current);
            }
            current = current.AddDays(1);
        }

        return availableDates;
    }
    
    public bool CanReschedule(int accommodationId, DateTime newStart, int nights)
    {
        return IsDateRangeAvailable(accommodationId, newStart, nights);
    }

    public void UpdateReservedDates(int reservationId, DateTime newStartDate, DateTime newEndDate)
    {
        var reservation =  _reservationRepo.GetById(reservationId);
        if (reservation == null)
            throw new InvalidOperationException("Reservation not found.");
        reservation.CheckInDate = newStartDate;
        _reservationRepo.Update(reservation);
    }

    public List<Reservation> GetAll()
    {
        return _reservationRepo.GetAll();
    }

    public void UpdateReservation(Reservation reservation)
    {
        _reservationRepo.Update(reservation);
    }
    
}