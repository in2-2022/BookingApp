using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class GuestNotificationService
{
    private readonly IGuestNotificationRepository _guestNotificationRepo;

    public GuestNotificationService()
    {
        _guestNotificationRepo = Injector.CreateInstance<IGuestNotificationRepository>();
    }
    
    public void CreateNotification(int guestId, int requestId, string message)
    {
        var notification = new GuestNotification
        {
            Id = _guestNotificationRepo.GetNextId(),
            GuestId = guestId,
            RequestId = requestId,
            Message = message,
            IsRead = false,
            RecievedAt = DateTime.Now
        };
        _guestNotificationRepo.Save(notification);
    }

    public IEnumerable<GuestNotificationDto> GetGuestNotifications(int guestId)
    {
        return _guestNotificationRepo.GetByGuestId(guestId)
            .Select(n => new GuestNotificationDto
            {
                Id = n.Id,
                Message = n.Message ,
                IsRead = n.IsRead,
                RecievedAt = n.RecievedAt
            });
    }

    public int GetUnreadCount(int guestId)
    {
        return _guestNotificationRepo.CountUnread(guestId);
    }

    public void MarkAsRead(int notificationId)
    {
        _guestNotificationRepo.MarkAsRead(notificationId);
    }
    
}