using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services.Dtos;

public class AccommodationDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location => $"{City}, {Country}";
    public string Country { get; set; }
    public string City { get; set; }
    public string Type { get; set; }
    public int MaxGuestsNumber { get; set; }
    public int MinDaysNumber { get; set; }
    public List<string> ImagePaths { get; set; }
    public string FirstImagePath => ImagePaths?.FirstOrDefault();
}