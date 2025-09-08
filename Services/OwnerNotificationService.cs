using System;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.Services;

public class OwnerNotificationService
{
    private readonly IOwnerNotificationRepository _ownerNotificationRepo;

    public OwnerNotificationService()
    {
        _ownerNotificationRepo = Injector.CreateInstance<IOwnerNotificationRepository>();
    }

    public void CreateNotification(int ownerId, string message)
    {
        var newNotification = new OwnerNotification
        {
            Id = _ownerNotificationRepo.GetNextId(),
            Text = message,
            OwnerId = ownerId,
            IsRead = false,
            RecievedAt = DateTime.Now
        };
        _ownerNotificationRepo.Save(newNotification);
    }
}