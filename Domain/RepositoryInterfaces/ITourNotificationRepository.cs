using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces
{
    public interface ITourNotificationRepository
    {
        List<TourNotification> GetAll();
        TourNotification GetById(int id);
        void Add(TourNotification notification);
        void Update(TourNotification notification);
        void Delete(TourNotification notification);
    }
}