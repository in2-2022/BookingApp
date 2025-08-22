using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class GuestNotificationRepository : IGuestNotificationRepository
{
    private readonly Serializer<GuestNotification> _serializer;
    private const string FilePath = "../../../Resources/Data/guestNotifications.csv";
    private List<GuestNotification> _guestNotifications;

    public GuestNotificationRepository()
    {
        _serializer = new Serializer<GuestNotification>();
        _guestNotifications = _serializer.FromCSV(FilePath);
    }
    
    public void Save(GuestNotification notification)
    {
        _guestNotifications.Add(notification);
        _serializer.ToCSV(FilePath, _guestNotifications);
    }

    public List<GuestNotification> GetByGuestId(int guestId)
    {
        return _guestNotifications.Where(r => r.GuestId == guestId).ToList();
        
    }

    public int CountUnread(int guestId)
    {
        return _guestNotifications.Count(r => r.GuestId==guestId && r.IsRead == false);
        
    }

    public void MarkAsRead(int notificationId)
    {
        GuestNotification notification = _guestNotifications.FirstOrDefault(r => r.Id == notificationId);
        if (notification != null)
        {
            notification.IsRead = true;
            _serializer.ToCSV(FilePath, _guestNotifications);
            //Save(notification);
        }
        
    }

    public int GetNextId()
    {
        if (_guestNotifications.Count == 0)
        {
            return 1;
        }
        
        return _guestNotifications.Max(r => r.Id) + 1;
        

    }
}