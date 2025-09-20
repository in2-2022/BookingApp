using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Model
{
    public enum TourRequestStatus
    {
        OnHold = 0,
        Approved,
        Invalid
    }
    public class TourRequest : ISerializable
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public Language Language { get; set; }
        public Location Location { get; set; }
        public List<int> Tourists { get; set; }
        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }

        public TourRequestStatus Status { get; set; }

        public DateTime ChosenDate { get; set; }

        public int UserId { get; set; } 

        public TourRequest()
        {
            Tourists = new List<int>();
            Status = TourRequestStatus.OnHold;
        }

        public TourRequest(string description, Language language, Location location, DateTime earliestDate, DateTime latestDate, int userId)
        {
            Description = description;
            Language = language;
            Location = location;
            EarliestDate = earliestDate;
            LatestDate = latestDate;
            UserId = userId;
            Status = TourRequestStatus.OnHold;
            Tourists = new List<int>();
        }

        public TourRequest(int id, string description, Language language, Location location, List<int> tourists, DateTime earliestDate, DateTime latestDate, TourRequestStatus status, DateTime chosenDate, int userId)
        {
            Id = id;
            Description = description;
            Language = language;
            Location = location;
            Tourists = tourists ?? new List<int>();
            EarliestDate = earliestDate;
            LatestDate = latestDate;
            Status = status;
            ChosenDate = chosenDate;
            UserId = userId;
        }


        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Description = Convert.ToString(values[1]);
            Language = (Language)Convert.ToInt32(values[2]);
            Location = new Location(Convert.ToString(values[3]));
            Tourists = values[4].Split(',').Select(id => Convert.ToInt32(id)).ToList();
            EarliestDate = Convert.ToDateTime(values[5]);
            LatestDate = Convert.ToDateTime(values[6]);
            Status = (TourRequestStatus)Convert.ToInt32(values[7]);
            ChosenDate = Convert.ToDateTime(values[8]);
            UserId = Convert.ToInt32(values[9]);
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Description,
                ((int)Language).ToString(),
                Location.ToString(),
                string.Join(",", Tourists),
                EarliestDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                LatestDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                ((int)Status).ToString(),
                ChosenDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                UserId.ToString()
            };

            return csvValues;
        }

        public override string ToString()
        {
            var touristsString = Tourists != null ? string.Join(", ", Tourists) : "No tourists";
            var locationString = Location != null ? Location.ToString() : "No location";
            var languageString = Enum.GetName(typeof(Language), Language);

            return $"ID: {Id}, Earliest Date: {EarliestDate:yyyy-MM-dd}, Latest Date: {LatestDate:yyyy-MM-dd}, Tourists: [{touristsString}], Location: {locationString}, Languages: {languageString}";
        }

    }
}
