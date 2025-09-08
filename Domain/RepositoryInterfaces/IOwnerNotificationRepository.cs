using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IOwnerNotificationRepository
{
    void Save(OwnerNotification notification);
    int GetNextId();
}