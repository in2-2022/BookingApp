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
    
    
    public List<ReservationDto> GetReservationsForGuest(int guestId)
    {
        var reservations = _reservationRepo.GetByGuestId(guestId);

        return reservations.Select(r =>
        {
            var accommodation = _accommodationService.GetById(r.AccommodationId);
            var ownerRatingService = new OwnerRatingService();
            
            bool canBeRated = DateTime.Now <= r.CheckOutDate.AddDays(5) && DateTime.Now >= r.CheckOutDate
                            && !ownerRatingService.HasGuestAlreadyRated(r.Id, r.GuestId);

            bool canBeRescheduled = DateTime.Now < r.CheckInDate && !r.IsCanceled;

            bool canBeCancelled = !r.IsCanceled; // ne moze otkazati već otkazanu
            if (canBeCancelled)
            {
                // minimum 1 dan pre check-in  ili prema vlasnikovom podesavanju
                int minDeadlineDays = Math.Max(1, accommodation.CancellationDaysNumber);
                canBeCancelled = DateTime.Now <= r.CheckInDate.AddDays(-minDeadlineDays);
            }
            
            DateTime? cancelUntil = null;
            if (canBeCancelled)
            {
                int minDeadlineDays = Math.Max(1, accommodation.CancellationDaysNumber);
                cancelUntil = r.CheckInDate.AddDays(-minDeadlineDays);
            }

            DateTime? rateUntil = null;
            if (canBeRated)
            {
                rateUntil = r.CheckOutDate.AddDays(5);
            }

            DateTime? rescheduleUntil = null;
            if (canBeRescheduled)
            {
                rescheduleUntil = r.CheckInDate;
            }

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
                CancelUntil = cancelUntil,
                RateUntil = rateUntil,
                RescheduleUntil = rescheduleUntil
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
    public void CancelReservation(int reservationId)
         {
             var reservation = _reservationRepo.GetById(reservationId);
     
             reservation.IsCanceled = true;
             _reservationRepo.Update(reservation); 
             
             var accommodation = _accommodationService.GetById(reservation.AccommodationId);
             
             
             if (accommodation != null)
             {
                _ownerNotificationService.CreateNotification(accommodation.OwnerId,
                    $"A guest has canceled a reservation in one of your accommodations: Accommodation: {accommodation.Name}," +
                    $"for dates: {reservation.CheckInDate:yyyy-MM-dd} - {reservation.CheckOutDate:yyyy-MM-dd}"
                    ); 
             } 
             
         }

  
    
}