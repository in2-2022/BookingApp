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

        public Location()
        {
        }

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

    public bool IsCompleted => StartDateTime.All(dt => dt < DateTime.Now);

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

    public string FirstImage =>
        System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images/rome1.jpg");

    public string StartDateTimeToString => string.Join(", ", StartDateTime.Select(dt => dt.ToString()));

    public List<DateTime> StartDateTimeFromCSV(string csv)
    {
        return ParseStartDates(csv);
    }
        public string ImagesToString => string.Join(", ", Images);

        public string FullKeypoints => string.Join(" - ", KeyPoints);

        public string GetInfo => "\n Tour name: " + Name + "\n Location: " + Location + "\n Language: " + Language + "\n Key points: " + FullKeypoints + "\n";

         /*   public List<DateTime> StartDateTimeFromCSV(string csv)
            {
                List<DateTime> starts = new List<DateTime>();
                int numberOfStarts = csv.Split(",").Length;

                for (int i = 0; i < numberOfStarts; i++)
                    starts.Add(Convert.ToDateTime(csv.Split(",")[i]));
                return starts;
            }
*/
    public string[] ToCSV()
    {
        return new string[]
        {
            Id.ToString(),
            Name ?? "",
            Location?.City ?? "",
            Location?.Country ?? "",
            Description ?? "",
            ((int)Language).ToString(),
            MaxNumberOfTourists.ToString(),
            KeyPointsToString ?? "",
            StartDateTimeToString ?? "",
            DurationInHours.ToString(),
            string.Join(",", Images) ?? ""
        };
    }

    public void FromCSV(string[] values)
    {
        Id = Convert.ToInt32(values[0]);
        Name = values[1];
        Location = ParseLocation(values[2], values[3]);
        Description = values[4];
        Language = values.Length > 5 ? (Language)Convert.ToInt32(values[5]) : Language.English;
        MaxNumberOfTourists = Convert.ToInt32(values[6]);
        KeyPoints = ParseKeyPoints(values[7]);
        StartDateTime = ParseStartDates(values[8]);
        DurationInHours = Convert.ToDouble(values[9]);
        Images = values.Length > 10 ? values[10].Split(",").ToList() : new List<string>();
    }

    
    // Helper metode (private)

    private Location ParseLocation(string city, string country)
        => new Location(city, country);

    private List<string> ParseKeyPoints(string csv)
        => csv.Split(",").ToList();

    private List<DateTime> ParseStartDates(string csv)
        => csv.Split(",").Select(s => Convert.ToDateTime(s)).ToList();
}
    
}