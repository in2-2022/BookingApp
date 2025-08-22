using System;
using System.Runtime.Serialization;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model;

public class GuestNotification : ISerializable
{

    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RequestId { get; set; }
    public string Message { get; set; }
    public bool IsRead { get; set; }
    public DateTime RecievedAt { get; set; }
    
    
    public GuestNotification(int id, int guestId, int requestId, string message, bool isRead, DateTime createdAt)
    {
        Id = id;
        GuestId = guestId;
        RequestId = requestId;
        Message = message;
        this.IsRead = isRead;
        RecievedAt = createdAt;
    }
    
    public GuestNotification(){}

    public string[] ToCSV()
    {
        return new string[]
        {
            Id.ToString(),
            GuestId.ToString(),
            RequestId.ToString(),
            Message,
            IsRead.ToString(),
            RecievedAt.ToString("yyyy-MM-dd")
        };
    }

    public void FromCSV(string[] values)
    {
        if (values.Length < 6)
        {
            throw new ArgumentException("Invalid number of values for ReschedulingRequest.");
        }
        
        Id = int.Parse(values[0]);
        GuestId = int.Parse(values[1]);
        RequestId = int.Parse(values[2]);
        Message = values[3];
        IsRead = bool.Parse(values[4]);
        RecievedAt = DateTime.Parse(values[5]);
    }
}