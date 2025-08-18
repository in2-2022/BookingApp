using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xaml.Schema;
using BookingApp.Model;
using System.Runtime.Serialization;

using BookingApp.Serializer;

namespace BookingApp.Model
{

    public enum Language
    {
        English = 0,
        Spanish,
        Russian,
        French,
        German,
        Italian,
        Mandarin,
        Hindi,
        Serbian,
        Any
    }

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
        
        public string FullLocation
        {
            get
            {
                if (string.IsNullOrEmpty(Country))
                    return City;
                if (string.IsNullOrEmpty(City))
                    return Country;
                return City + ", " + Country;
            }
        }        

        public override string ToString()
        {
            return City + "," + Country;
        }

    }



    public class Tour : Serializer.ISerializable
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public Location Location { get; set; }
            public string Description { get; set; }

            public Language Language { get; set; }

            public int MaxNumberOfTourists { get; set; }
            public List<string> KeyPoints { get; set; }
            public List<DateTime> StartDateTime { get; set; }
            public double DurationInHours { get; set; }
            public List<string> Images { get; set; }


            public Tour()
            {
                KeyPoints = new List<string>();
                StartDateTime = new List<DateTime>();
                Images = new List<string>();
            }

            public Tour(string name, Location location, string description, Language language, int maxTourists,
                List<string> keyPoints, List<DateTime> startDateTime, double durationInHours, List<string> images)
            {
                Name = name;
                Location = location;
                Description = description;
                Language = language;
                MaxNumberOfTourists = maxTourists;
                KeyPoints = keyPoints;
                StartDateTime = startDateTime;
                DurationInHours = durationInHours;
                Images = images;
            }

                 public string KeyPointsToString => string.Join(",", KeyPoints);

        public string StartDateTimeToString => string.Join(", ", StartDateTime.Select(dt => dt.ToString()));

        public string ImagesToString => string.Join(", ", Images);

        public string FullKeypoints => string.Join(" - ", KeyPoints);

        public string GetInfo => "\n Tour name: " + Name + "\n Location: " + Location + "\n Language: " + Language + "\n Key points: " + FullKeypoints + "\n";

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
                    ((int)Language).ToString() ?? "",
                    MaxNumberOfTourists.ToString() ?? "",
                    KeyPointsToString ?? "",
                    StartDateTimeToString ?? "",
                    DurationInHours.ToString() ?? "",
                    string.Join(",", Images) ?? ""
                };

                return csvValues;
            }

            public void FromCSV(string[] values)
            {
                Id = Convert.ToInt32(values[0]);
                Name = values[1];
                Location = new Location(values[2], values[3]);
                Description = values[4];
                Language = (Language)Convert.ToInt32(values[5]);
                MaxNumberOfTourists = Convert.ToInt32(values[6]);
                KeyPoints = values[7].Split(",").ToList();
                StartDateTime = StartDateTimeFromCSV(values[8]);
                DurationInHours = Convert.ToDouble(values[9]);
                Images = values[10].Split(",").ToList();
            }

        }
    
}