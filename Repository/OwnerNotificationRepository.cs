using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class OwnerNotificationRepository : IOwnerNotificationRepository
{
    private readonly Serializer<OwnerNotification> _serializer;
    private const string FilePath = "../../../Resources/Data/ownerNotifications.csv";
    private List<OwnerNotification> _ownerNotifications;

    public OwnerNotificationRepository()
    {
        _serializer = new Serializer<OwnerNotification>();
        _ownerNotifications = _serializer.FromCSV(FilePath);
    }

    public void Save(OwnerNotification notification)
    {
        _ownerNotifications.Add(notification);
        _serializer.ToCSV(FilePath, _ownerNotifications);
    }
    
    public int GetNextId()
    {
        if (_ownerNotifications.Count == 0)
        {
            return 1;
        }
        
        return _ownerNotifications.Max(r => r.Id) + 1;
        

    }

    public List<OwnerNotification> GetByOwnerId(int ownerId)
    {
        return _ownerNotifications.Where(r => r.OwnerId == ownerId).ToList();
    }



    public void Update(OwnerNotification notification)
    {
        _ownerNotifications = _serializer.FromCSV(FilePath);
        var index = _ownerNotifications.FindIndex(a => a.Id == notification.Id);
        if (index >= 0)
        {
            _ownerNotifications[index] = notification;
            _serializer.ToCSV(FilePath, _ownerNotifications);
        }
    }
    
    public List<OwnerNotification> GetAll()
    {
        return _ownerNotifications;
    }
    
}