using System;
using System.Collections.Generic;

namespace BookingApp.Services.Dtos;

public class OwnerRatingDto
{
    public string AccommodationName { get; set; }
    public string OwnerName { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public bool CanBeRated { get; set; }   // true ako nije proslo 5 dana od boravka i nije vec ocenjen
    public int ReservationId { get; set; }

    // ako je već ocenjeno
    public int? Cleanliness { get; set; }
    public int? OwnerCorrectness { get; set; }
    public string Comment { get; set; }
    public List<string> ImagePaths { get; set; }
}