using System;
using System.Collections.Generic;

namespace BookingApp.Services.Dtos;

public class TourReviewDto
{
    /// DTO za slanje podataka o recenziji ture
    public int TourId { get; set; }
    public int TourRealizationId { get; set; }
    public int TouristId { get; set; }

    public int KnowledgeRating { get; set; }
    public int LanguageRating { get; set; }
    public int InterestingnessRating { get; set; }

    public string Comment { get; set; }
    public List<string> Images { get; set; } = new List<string>();

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
}