using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface ITouristNotificationRepository
{
    List<TouristNotification> GetAll();
    List<TouristNotification> GetByTouristId(int touristId);
    void Add(TouristNotification notification);
}