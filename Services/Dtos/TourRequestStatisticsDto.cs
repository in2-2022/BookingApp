using System.Collections.Generic;

namespace BookingApp.Services.Dtos;

public class TourRequestStatisticsDto
{
    public string Location { get; set; }  
    public string Language { get; set; }  
    public int Year { get; set; }         
    public int TotalRequests { get; set; }
    public Dictionary<int, int> YearlyStats { get; set; }    
    public Dictionary<int, int> MonthlyStats { get; set; }   
    
    public TourRequestStatisticsDto()
    {
        YearlyStats = new Dictionary<int, int>();
        MonthlyStats = new Dictionary<int, int>();
    }
}