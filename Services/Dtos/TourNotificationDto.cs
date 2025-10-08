using System;

namespace BookingApp.Services.Dtos
{
    public class TourNotificationDto
    {
        public int NotificationId { get; set; }
        public int TourId { get; set; }
        public string TourName { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public DateTime SelectedStartTime { get; set; }
        public double DurationInHours { get; set; }
        public string Language { get; set; }
        public bool IsRead { get; set; }

        public string FormattedMessage => 
            $"Your tour '{TourName}' has been accepted!\n\n" +
            $"Location: {Location}\n" +
            $"Start Time: {SelectedStartTime:dddd, MMMM dd, yyyy 'at' HH:mm}\n" +
            $"Duration: {DurationInHours} hours\n" +
            $"Language: {Language}\n\n" +
            $"Please arrive 15 minutes before the start time. We look forward to seeing you!";

        public string ShortMessage => 
            $"Your tour '{TourName}' has been accepted for {SelectedStartTime:dd.MM.yyyy HH:mm}";
    }
}