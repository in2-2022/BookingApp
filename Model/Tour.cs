using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.Serialization;

using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class Location 
    {

        public string City { get; set; }
        public string Country { get; set; }


        public Location(string city, string country)
        {
            City = city;
            Country = country;
        }

        public Location(string location)
        {
            City = location.Split(',')[0];
            Country = location.Split(',')[1];
        }

        public Location()
        {
        }

        public override string ToString()
        {
            return City + "," + Country;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            throw new NotImplementedException();
        }
    }



    public class Tour : Serializer.ISerializable
    {


        public Tour(string name, Location location, string description, string language, int maxNumberOfTourists, List<string> keyPoints, List<DateTime> startDateTime, double durationInHours, List<string> images)
        {
            Name = name;
            Location = location;
            Description = description;
            Language = language;
            MaxNumberOfTourists = maxNumberOfTourists;
            KeyPoints = keyPoints;
            StartDateTime = startDateTime;
            DurationInHours = durationInHours;
            Images = images;
        }

        public Tour()
        {
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int MaxNumberOfTourists { get; set; }
        public List<string> KeyPoints { get; set; }
        public List<DateTime> StartDateTime { get; set; }
        public double DurationInHours { get; set; }
        public List<string> Images { get; set; }


        public string KeyPointsToString => string.Join(",", KeyPoints);

        public string StartDateTimeToString => string.Join(", ", StartDateTime);

        public string ImagesToString => string.Join(", ", Images);

        public List<DateTime> StartDateTimeFromCSV(string csv)
        {
            List<DateTime> starts = new List<DateTime>();
            int numberOfStarts = csv.Split(",").Length;

            for (int i = 0; i < numberOfStarts; i++)
                starts.Add(Convert.ToDateTime(csv.Split(",")[i]));
            return starts;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString() ?? "",
                Name ?? "",
                Location.ToString() ?? "",
                Description ?? "",
                Language.ToString() ?? "",
                MaxNumberOfTourists.ToString() ?? "",
                KeyPointsToString ?? "",
                StartDateTimeToString  ?? "",
                DurationInHours.ToString() ?? "",
                string.Join(",", Images) ?? ""
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];
            Location = new Location(values[2]);
            Description = values[3];
            Language = values[4];
            MaxNumberOfTourists = Convert.ToInt32(values[5]);
            KeyPoints = values[6].Split(",").ToList();
            StartDateTime = StartDateTimeFromCSV(values[7]);
            DurationInHours = Convert.ToDouble(values[8]);
            Images = values[9].Split(",").ToList();
        }

    }

}