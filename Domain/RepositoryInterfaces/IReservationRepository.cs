using System;
using System.Collections.Generic;
using BookingApp.Model;
using BookingApp.Services.Dtos;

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
    
    //statistics⬇️⬇️
    Dictionary<string, AccommodationStatisticMonthDto> GetReservationStatisticsByMonth(int accommodationId, int year);
    int GetTotalReservationsMonth(int accommodationId, int year, string monthName);
    int GetCancelledReservationsMonth(int accommodationId, int year, string monthName);
    int GetMovedReservationsMonth(int accommodationId, int year, string monthName);
    //statistics⬇️⬇️
    Dictionary<int, AccommodationYearStatisticDto> GetReservationStatisticsByYear(int accommodationId);
    int GetTotalReservationsYear(int accommodationId, int year);
    int GetCancelledReservationsYear(int accommodationId, int year);
    int GetMovedReservationsYear(int accommodationId, int year);
    int GetReservationDurationYear(int accommodationId, int year);
    int GetReservationDurationMonth(int accommodationId, int year, string monthName);
}