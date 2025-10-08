using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;


namespace BookingApp.Model
{
    public class Accommodation : ISerializable
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public int OwnerId { get; set; }
        public string Country { get; set; }
        public string City { get; set; }

        public enum AccommodationType
        {
            Apartment,
            House,
            Cottage
        }

        public AccommodationType Type { get; set; }
        public int MaxGuestsNumber { get; set; }
        public int MinReservationDays { get; set; }
        public int CancellationDaysNumber { get; set; }
        public List<string> ImagePaths { get; set; }
        public bool IsDeleted { get; set; } = false;

        public string CityCountry => $"{City}, {Country}";

        public Accommodation()
        {
        }

        public Accommodation(int id, string name, int ownerId, string country, string city, AccommodationType type,
            int maxGuestsNumber, int minReservationDays, int cancellationDaysNumber, List<string> imagePaths)
        {
            Id = id;
            Name = name;
            OwnerId = ownerId;
            Country = country;
            City = city;
            Type = type;
            MaxGuestsNumber = maxGuestsNumber;
            MinReservationDays = minReservationDays;
            CancellationDaysNumber = cancellationDaysNumber;
            ImagePaths = imagePaths;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                OwnerId.ToString(),
                Country,
                City,
                Type.ToString(),
                MaxGuestsNumber.ToString(),
                MinReservationDays.ToString(),
                CancellationDaysNumber.ToString(),
                string.Join(",", ImagePaths),
                IsDeleted.ToString() // nova kolona na kraju
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            OwnerId = int.Parse(values[2]);
            Country = values[3];
            City = values[4];
            Type = Enum.Parse<AccommodationType>(values[5]);
            MaxGuestsNumber = int.Parse(values[6]);
            MinReservationDays = int.Parse(values[7]);
            CancellationDaysNumber = int.Parse(values[8]);
            ImagePaths = values[9].Split(',').ToList();

            // Ako CSV ima novu kolonu, učitaj IsDeleted, inače ostavi false
            if (values.Length > 10)
                IsDeleted = bool.Parse(values[10]);
            else
                IsDeleted = false;
        }

    }
}