using System;

namespace BookingApp.Services.Dtos;

public class GuestRatingDto
{
    public string AccommodationName { get; set; }
    public string OwnerName { get; set; }
    public int Cleanliness { get; set; } // /5
    public int AdherenceToRules { get; set; } // /5
    public string Comment { get; set; }
    public DateTime CreationTime { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
}