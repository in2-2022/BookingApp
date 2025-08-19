namespace BookingApp.Services.Dtos;

public class GuestReschedulingRequestDto
{
    public string AccommodationName { get; set; }
    public string RequestedDates { get; set; } 
    public string Status { get; set; }
    public string OwnersComment { get; set; }
    public string CreatedAt { get; set; }  //kada je napravljen request
}