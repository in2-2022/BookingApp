using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Services;

public class TourReservationService
{
    private readonly ITourRepository _tourRepo;
    private readonly ITourReservationRepository _reservationRepo;

    public TourReservationService(ITourRepository tourRepo, ITourReservationRepository reservationRepo)
    {
        _tourRepo = tourRepo;
        _reservationRepo = reservationRepo;
    }

    // Kreira i čuva rezervaciju, ažurira slobodna mesta ture
    public bool MakeReservation(Tour tour, List<TourParticipant> participants, out string message)
    {
        if (tour == null)
        {
            message = "Tour is null.";
            return false;
        }

        if (participants == null || participants.Count == 0)
        {
            message = "No participants entered.";
            return false;
        }

        if (participants.Any(p => string.IsNullOrWhiteSpace(p.FirstName) || string.IsNullOrWhiteSpace(p.LastName)))
        {
            message = "All participants must have first and last name.";
            return false;
        }

        if (tour.MaxNumberOfTourists < participants.Count)
        {
            message = $"Not enough spots. Available: {tour.MaxNumberOfTourists}";
            return false;
        }

        // Kreiraj rezervaciju
        var reservation = new TourReservation
        {
            TourRealizationId = tour.Id,
            Participants = new List<TourParticipant>(participants),
            CreatedAt = DateTime.Now
        };

        // Smanji broj slobodnih mesta
        tour.MaxNumberOfTourists -= participants.Count;
        _tourRepo.Update(tour);

        // Sačuvaj rezervaciju
        _reservationRepo.Save(reservation);

        message = "Reservation successful!";
        return true;
    }

    // Saves a tour reservation directly
    public TourReservation Save(TourReservation reservation)
    {
        return _reservationRepo.Save(reservation);
    }

    // Gets all reservations
    public List<TourReservation> GetAll()
    {
        return _reservationRepo.GetAll();
    }

    // Gets reservation by ID
    public TourReservation GetById(int id)
    {
        return _reservationRepo.GetById(id);
    }

    // Gets all reservations for a specific tour realization
    public List<TourReservation> GetAllByRealizationId(int realizationId)
    {
        return _reservationRepo.GetAllByRealizationId(realizationId);
    }

    // Gets all reservations for a specific tourist
    public List<TourReservation> GetAllByTouristId(int touristId)
    {
        return _reservationRepo.GetAll()
            .Where(r => r.TouristId == touristId)
            .ToList();
    }

    // Prikaz alternativnih tura na istoj lokaciji
    public List<Tour> GetAlternativeTours(Tour selectedTour)
    {
        return _tourRepo.GetToursByLocation(selectedTour.Location)
                        .Where(t => t.Id != selectedTour.Id && t.MaxNumberOfTourists > 0)
                        .ToList();
    }

    // Cancels a reservation
    public void CancelReservation(int reservationId)
    {
        _reservationRepo.CancelReservation(reservationId);
    }

    // Deletes a reservation

    public void Delete(TourReservation reservation)
    {
        _reservationRepo.Delete(reservation);
    }

    // Updates a reservation
    public TourReservation Update(TourReservation reservation)
    {
        return _reservationRepo.Update(reservation);
    }
}