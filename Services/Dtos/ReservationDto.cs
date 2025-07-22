using System;

namespace BookingApp.Services.Dtos;

public class ReservationDto
{
    public int ReservationId { get; set; }
    public string AccommodationName { get; set; }
    public int NumberOfNights { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate => CheckInDate.AddDays(NumberOfNights);   //automatically calculated property
    public bool CanBeRated { get; set; }
    
}