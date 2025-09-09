using System;

namespace BookingApp.ViewModels
{
    // DTO specifically for displaying tour reviews in the UI
    public class TourReviewDisplayDto
    {
        public int Id { get; set; }
        public string TourName { get; set; }
        public float AverageGrade { get; set; }
        public string TouristName { get; set; }
        public string BonusComment { get; set; }
        public string ArrivalKeyPoint { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReported { get; set; }
    }
}