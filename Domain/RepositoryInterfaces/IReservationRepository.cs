using System;
using System.Collections.Generic;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IReservationRepository
{
    List<Reservation> GetAll();
    void Save(Reservation reservation);
    int GetNextId();
    List<Reservation> GetByGuestId(int guestId);
    Reservation GetById(int id);
    List<Reservation> GetReservationsForAccommodation(int  accommodationId);
    void Update(Reservation reservation);
}