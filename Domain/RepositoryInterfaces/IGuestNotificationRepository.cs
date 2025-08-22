using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IGuestNotificationRepository
{
    void Save(GuestNotification notification);
    List<GuestNotification> GetByGuestId(int guestId);
    int CountUnread(int guestId);
    void MarkAsRead(int notificationId);
    int GetNextId();
}