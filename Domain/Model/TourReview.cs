using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model;

public class TourReview : ISerializable
{
    public int Id { get; set; }
    public int TouristId { get; set; }
    public int TourRealizationId { get; set; }
    public int TourId { get; set; }
    public int GuideKnowledge { get; set; }
    public int GuideLanguageSkills { get; set; }
    public int TourGrade { get; set; }
    public string BonusComment { get; set; }
    public List<string> Images { get; set; }
    public string ArrivalKeyPoint { get; set; }
    public bool IsReported { get; set; }
    public DateTime CreatedAt { get; set; } 

    public TourReview()
    {
        Images = new List<string>();
        CreatedAt = DateTime.Now;
    }

    public string[] ToCSV()
    {
        return new string[]
        {
            Id.ToString(),
            TourId.ToString(),                // Fixed order: TourId comes second
            TouristId.ToString(),             // TouristId comes third  
            TourRealizationId.ToString(),
            GuideKnowledge.ToString(),
            GuideLanguageSkills.ToString(),
            TourGrade.ToString(),
            BonusComment ?? "",
            $"\"{string.Join(",", Images)}\"", // Keep quotes around images
            ArrivalKeyPoint ?? "",
            IsReported.ToString(),
            CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss") // Added missing CreatedAt field
        };
    }

    public void FromCSV(string[] csvValues)
    {
        if (csvValues.Length < 12) return; // Now expecting 12 fields

        Id = ConvertToInt(csvValues[0]);
        TourId = ConvertToInt(csvValues[1]);          // Fixed order
        TouristId = ConvertToInt(csvValues[2]);       // Fixed order
        TourRealizationId = ConvertToInt(csvValues[3]);
        GuideKnowledge = ConvertToInt(csvValues[4]);
        GuideLanguageSkills = ConvertToInt(csvValues[5]);
        TourGrade = ConvertToInt(csvValues[6]);
        BonusComment = csvValues[7];
        
        // Handle images with quotes
        string imageString = csvValues[8].Trim('"');
        Images = string.IsNullOrEmpty(imageString) ? new List<string>() : imageString.Split(',').ToList();
        
        ArrivalKeyPoint = csvValues[9];
        IsReported = ConvertToBool(csvValues[10]);
        CreatedAt = ConvertToDateTime(csvValues[11]); // Added missing CreatedAt parsing
    }

    private int ConvertToInt(string stringValue)
    {
        return int.TryParse(stringValue, out int result) ? result : -1;
    }

    private bool ConvertToBool(string stringValue)
    {
        return bool.TryParse(stringValue, out bool result) && result;
    }
    
    private DateTime ConvertToDateTime(string stringValue)
    {
        return DateTime.TryParse(stringValue, out DateTime result) ? result : DateTime.Now;
    }

    public string ImagesToString => string.Join(", ", Images);
}