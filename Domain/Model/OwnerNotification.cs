using System;
using System.Runtime.Serialization;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model;

public class OwnerNotification:ISerializable
{

    public int Id { get; set; }
    public string Text { get; set; }
    public int OwnerId { get; set; }
    public DateTime RecievedAt { get; set; }
    public bool IsRead { get; set; }
    
    public OwnerNotification(){}
    
    
    public OwnerNotification(int id, string text, int ownerId, DateTime recievedAt, bool isRead)
    {
        Id = id;
        Text = text;
        OwnerId = ownerId;
        RecievedAt = recievedAt;
        IsRead = isRead;
    }

    public string[] ToCSV()
    {
        return new string[]
        {
            Id.ToString(),
            Text,
            OwnerId.ToString(),
            RecievedAt.ToString("yyyy-MM-dd"),
            IsRead.ToString()
        };
    }

    public void FromCSV(string[] values)
    {
        if (values.Length != 5)
        {
            throw new ArgumentException("Invalid number of values for Reservation.");
        }
        
        Id = int.Parse(values[0]);
        Text = values[1];
        OwnerId = int.Parse(values[2]);
        RecievedAt = DateTime.Parse(values[3]);
        IsRead = bool.Parse(values[4]);
    }
    
    
}