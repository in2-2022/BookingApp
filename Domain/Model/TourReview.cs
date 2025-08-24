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
            TouristId.ToString(),
            TourRealizationId.ToString(),
            TourId.ToString(),
            GuideKnowledge.ToString(),
            GuideLanguageSkills.ToString(),
            TourGrade.ToString(),
            BonusComment ?? "",
            string.Join(",", Images),
            ArrivalKeyPoint ?? "",
            IsReported.ToString()
            };
        }

        public void FromCSV(string[] csvValues)
        {
            if (csvValues.Length < 11) return;

            Id = ConvertToInt(csvValues[0]);
            TouristId = ConvertToInt(csvValues[1]);
            TourRealizationId = ConvertToInt(csvValues[2]);
            TourId = ConvertToInt(csvValues[3]);
            GuideKnowledge = ConvertToInt(csvValues[4]);
            GuideLanguageSkills = ConvertToInt(csvValues[5]);
            TourGrade = ConvertToInt(csvValues[6]);
            BonusComment = csvValues[7];
            Images = csvValues[8].Split(',').ToList();
            ArrivalKeyPoint = csvValues[9];
            IsReported = ConvertToBool(csvValues[10]);
        }

        private int ConvertToInt(string stringValue)
        {
            return int.TryParse(stringValue, out int result) ? result : -1;
        }

        private bool ConvertToBool(string stringValue)
        {
            return bool.TryParse(stringValue, out bool result) && result;
        }

        public string ImagesToString => string.Join(", ", Images);
  
}