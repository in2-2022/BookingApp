using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IOwnerNotificationRepository
{
    void Save(OwnerNotification notification);
    int GetNextId();
    List<OwnerNotification> GetByOwnerId(int ownerId);
    void Update(OwnerNotification notification);

    List<OwnerNotification> GetAll();
}