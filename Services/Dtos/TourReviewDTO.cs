using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    class TourReviewDto
    {
        public string TourName { get; set; }
        public float AverageGrade { get; set; }
        public string TouristName { get; set; }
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

        

        public TourReviewDto(string tourName, DateTime createdAt, float averageGrade, string touristName, int id, int touristId, int tourRealizationId, int tourId, int guideKnowledge, int guideLanguageSkills, int tourGrade, string bonusComment, List<string> images, string arrivalKeyPoint, bool isReported)
        {
            TourName = tourName;
            CreatedAt = CreatedAt;
            AverageGrade = (GuideKnowledge+GuideLanguageSkills+TourGrade)/3;
            TouristName = touristName;
            Id = id;
            TouristId = touristId;
            TourRealizationId = tourRealizationId;
            TourId = tourId;
            GuideKnowledge = guideKnowledge;
            GuideLanguageSkills = guideLanguageSkills;
            TourGrade = tourGrade;
            BonusComment = bonusComment;
            Images = images;
            ArrivalKeyPoint = arrivalKeyPoint;
            IsReported = isReported;
        }

        public TourReviewDto(int id, string tourName, float averageGrade, string touristName, string bonusComment, string arrivalKeyPoint, DateTime createdAt)
        {
            Id = id;
            TourName = tourName;
            AverageGrade = averageGrade;
            TouristName = touristName;
            BonusComment = bonusComment;
            ArrivalKeyPoint = arrivalKeyPoint;
            createdAt = createdAt;
        }
    }
}
