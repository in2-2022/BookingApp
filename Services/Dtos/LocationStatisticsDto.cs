namespace BookingApp.Services.Dtos;

public class LocationStatisticsDto
{
    public int AccommodationId { get; set; }
    public string Location { get; set; }
    public double OccupancyPercentage { get; set; }  // [%]
    public int ReservationsCount { get; set; }
}