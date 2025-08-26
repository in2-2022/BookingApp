using BookingApp.Domain.Model;

namespace BookingApp.Services.Dtos;

public class Location
{
    public string City { get; set; }
    public string Country { get; set; }

    public override string ToString()
    {
        return $"{City}, {Country}";
    }
}

public class TourRealizationDto
{
    public string TourName { get; set; }
    
    public Location Location { get; set; }
    public string Description { get; set; }
    public string CurrentKeyPointName { get; set; }

    // Ako želiš da možeš da pozoveš JoinTour_Click
    // i dalje čuvaš referencu na originalni TourRealization
    public TourRealization Original { get; set; }
}