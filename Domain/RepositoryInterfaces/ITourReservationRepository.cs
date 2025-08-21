using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.RepositoryInterfaces
{
    internal interface ITourReservationRepository
    {
        List<TourReservation> GetAll();
        List<TourReservation> GetAllByRealizationId(int realizationId);
        TourReservation GetById(int id);
        TourReservation Save(TourReservation reservation);

        void Delete(TourReservation reservation);
        void DeleteAllByRealizationId(int realizationId);
        TourReservation Update(TourReservation reservation);
        int NextId();
    }
}