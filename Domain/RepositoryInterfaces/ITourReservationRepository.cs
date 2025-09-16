using System.Collections.Generic;
using BookingApp.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface ITourReservationRepository
{
    List<TourReservation> GetAll();
    TourReservation GetById(int id);
    List<TourReservation> GetAllByRealizationId(int realizationId);
    TourReservation Save(TourReservation reservation);
    int NextId();
    void Delete(TourReservation reservation);
    void DeleteAllByRealizationId(int realizationId);
    TourReservation Update(TourReservation reservation);
    void CancelReservation(int reservationId);
}