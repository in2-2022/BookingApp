using System;
using System.Text.Json.Serialization;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model;

 public enum TourRequestStatus
    {
        OnHold = 0,   // Na čekanju
        Approved,     // Prihvaćen
        Invalid       // Nevažeći
    }
 //[JsonSerializable(typeof(TourRequest))]

    public class TourRequest : ISerializable
    {
        
        public int Id { get; set; }
        public int TouristId { get; set; }
        public string City { get; set; }
       
        //[JsonIgnore]
        public string Country { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int PeopleCount { get; set; }
        
        //[JsonIgnore]
        public string PeopleInfo { get; set; }
        
        //[JsonIgnore]
        public DateTime StartDate { get; set; }
        
        //[JsonIgnore]
        public DateTime EndDate { get; set; }
        public TourRequestStatus Status { get; set; }
        
       

        public TourRequest() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TouristId.ToString(),
                City ?? "",
                Country ?? "",
                Description ?? "",
                Language ?? "",
                PeopleCount.ToString(),
                PeopleInfo ?? "",
                StartDate.ToString("yyyy-MM-dd"),
                EndDate.ToString("yyyy-MM-dd"),
                Status.ToString(),
              
            };
        }

        public void FromCSV(string[] csvValues)
        {
            if (csvValues.Length < 11) return;

            Id = ConvertToInt(csvValues[0]);
            TouristId = ConvertToInt(csvValues[1]);
            City = csvValues[2];
            Country = csvValues[3];
            Description = csvValues[4];
            Language = csvValues[5];
            PeopleCount = ConvertToInt(csvValues[6]);
            PeopleInfo = csvValues[7];
            StartDate = ConvertToDate(csvValues[8]);
            EndDate = ConvertToDate(csvValues[9]);
            Status = ConvertToStatus(csvValues[10]);
        }

        private int ConvertToInt(string stringValue)
        {
            return int.TryParse(stringValue, out int result) ? result : -1;
        }

        private DateTime ConvertToDate(string stringValue)
        {
            return DateTime.TryParse(stringValue, out DateTime result) ? result : DateTime.MinValue;
        }

        private TourRequestStatus ConvertToStatus(string stringValue)
        {
            return Enum.TryParse(stringValue, true, out TourRequestStatus result) ? result : TourRequestStatus.OnHold;
        }
    }