using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services.Dtos;

public class OwnerRatingDto
{
    public string AccommodationName { get; set; }
    public string OwnerName { get; set; }
    public string GuestName { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public bool CanBeRated { get; set; }
    public int ReservationId { get; set; }

    public int Cleanliness { get; set; }
    public int OwnerCorrectness { get; set; }
    public string Comment { get; set; }
    public List<string> ImagePaths { get; set; }

    // ObservableCollection<string> sa 5 elemenata za stars
    public ObservableCollection<string> CleanlinessStars => GenerateStars(Cleanliness);
    public ObservableCollection<string> OwnerCorrectnessStars => GenerateStars(OwnerCorrectness);

    private ObservableCollection<string> GenerateStars(int rating)
    {
        var stars = new ObservableCollection<string>();
        for (int i = 1; i <= 5; i++)
            stars.Add(i <= rating ? "Gold" : "LightGray");
        return stars;
    }
}