using System.Collections.Generic;

namespace BookingApp.Services.Dtos;

public class TourRequestStatisticsDto
{
    public double AcceptedPercentage { get; set; }
    public double RejectedPercentage { get; set; }
    public Dictionary<string, int> RequestsByLanguage { get; set; } = new();
    public Dictionary<string, int> RequestsByLocation { get; set; } = new();
    public double AveragePeoplePerAccepted { get; set; }
}