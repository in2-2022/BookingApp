using System;

namespace BookingApp.Services.Dtos;

public class GuestNotificationDto
{
    public int Id { get; set; }
    public string AccommodationName { get; set; }
    public string Message { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public string Status { get; set; } // Confirmed / Denied
    public bool IsRead { get; set; }   //da li je kliknuto na see my requests da bi se procitala poruka
    public DateTime ReceivedAt { get; set; }  //kada je vlasnik kliknuo approve/decline
}