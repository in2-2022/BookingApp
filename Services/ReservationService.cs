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
    private readonly AccommodationService _accommodationService = new AccommodationService();
    private readonly OwnerNotificationService _ownerNotificationService = new OwnerNotificationService();

    public ReservationService()
    {
        _reservationRepo = Injector.CreateInstance<IReservationRepository>();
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
    
   
    
    public List<ReservationDto> GetReservationsForGuest(int guestId)
    {
        var reservations = _reservationRepo.GetByGuestId(guestId);

        return reservations.Select(r =>
        {
            var accommodation = _accommodationService.GetById(r.AccommodationId);
            var ownerRatingService = new OwnerRatingService();
            bool canBeRated = CanBeRated(r, ownerRatingService);
            bool canBeRescheduled = CanBeRescheduled(r);
            bool canBeCancelled = CanBeCancelled(r, accommodation);

            return new ReservationDto
            {
                ReservationId = r.Id,
                AccommodationName = accommodation?.Name ?? "Unknown",
                NumberOfNights = r.NumberOfNights,
                CheckInDate = r.CheckInDate,
                CanBeRated = canBeRated,
                CanBeRescheduled = canBeRescheduled,
                CanBeCancelled = canBeCancelled,
                IsCanceled = r.IsCanceled,
                FirstImagePath = accommodation.ImagePaths.FirstOrDefault(),
                CancelUntil = GetCancelUntil(r, accommodation, canBeCancelled),
                RateUntil = GetRateUntil(r, canBeRated),
                RescheduleUntil = GetRescheduleUntil(r, canBeRescheduled)
            };
        }).ToList();
    }
    
    private bool CanBeRated(Reservation r, OwnerRatingService ownerRatingService)
    {
        return DateTime.Now <= r.CheckOutDate.AddDays(5)
               && DateTime.Now >= r.CheckOutDate
               && !ownerRatingService.HasGuestAlreadyRated(r.Id, r.GuestId);
    }

    private bool CanBeRescheduled(Reservation r)
    {
        return DateTime.Now < r.CheckInDate && !r.IsCanceled;
    }

    private bool CanBeCancelled(Reservation r, Accommodation accommodation)
    {
        if (r.IsCanceled) return false;

        int minDeadlineDays = Math.Max(1, accommodation.CancellationDaysNumber);
        return DateTime.Now <= r.CheckInDate.AddDays(-minDeadlineDays);
    }

    private DateTime? GetCancelUntil(Reservation r, Accommodation accommodation, bool canBeCancelled)
    {
        if (!canBeCancelled) return null;
        int minDeadlineDays = Math.Max(1, accommodation.CancellationDaysNumber);
        return r.CheckInDate.AddDays(-minDeadlineDays);
    }

    private DateTime? GetRateUntil(Reservation r, bool canBeRated)
    {
        return canBeRated ? r.CheckOutDate.AddDays(5) : null;
    }

    private DateTime? GetRescheduleUntil(Reservation r, bool canBeRescheduled)
    {
        return canBeRescheduled ? r.CheckInDate : null;
    }
    
 
    // pronadji dostupne pocetne datume unutar opsega (from-to) za zadati broj noci
    public List<DateTime> FindAvailableStartDates(int accommodationId, DateTime from, DateTime to, int nights)
    {
        List<DateTime> availableDates = new List<DateTime>();

        // Prolazimo kroz svaki dan od from do (to - nights + 1)
        DateTime current = from;

        // zadnji dan kada može poceti rezervacija je to - nights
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
    
    // Proveri da li je zadati opseg slobodan (nema preklapanja sa postojećim rezervacijama)
    private bool IsDateRangeAvailable(int accommodationId, DateTime startDate, int nights)
    {
        var endDate = startDate.AddDays(nights);

        var reservations = _reservationRepo.GetReservationsForAccommodation(accommodationId);

        foreach (var res in reservations)
        {
            if (res.IsCanceled)
                continue; // ignorisi otkazane rezervacije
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
    public void CancelReservation(int reservationId)
         {
             var reservation = _reservationRepo.GetById(reservationId);
     
             reservation.IsCanceled = true;
             _reservationRepo.Update(reservation); 
             
             var accommodation = _accommodationService.GetById(reservation.AccommodationId);

            _ownerNotificationService.CreateNotification(accommodation.OwnerId,
                $"A guest has canceled a reservation in one of your accommodations: Accommodation: {accommodation.Name}," +
                $"for dates: {reservation.CheckInDate:yyyy-MM-dd} - {reservation.CheckOutDate:yyyy-MM-dd}"
                ); 
             
         }

  
    
}