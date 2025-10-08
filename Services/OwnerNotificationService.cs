using System;
using System.Collections.Generic;
using System.Linq;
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

    public List<OwnerNotification> GetByOwnerId(int ownerId)
    {
        return _ownerNotificationRepo.GetByOwnerId(ownerId);
    }

    public void Update(OwnerNotification notification)
    { 
        _ownerNotificationRepo.Update(notification);
    }
    
    public void MarkAsRead(int id)
    {
        var notification = _ownerNotificationRepo.GetAll().FirstOrDefault(n => n.Id == id);
        if (notification != null)
        {
            notification.IsRead = true;
            _ownerNotificationRepo.Update(notification);
        }
    }

    public int GetNextId()
    {
        return _ownerNotificationRepo.GetNextId();
    }
    
}