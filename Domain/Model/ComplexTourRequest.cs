using System;
using System.Collections.Generic;
using System.Text.Json;
using BookingApp.Serializer;
using System.Text.Json.Serialization;


namespace BookingApp.Domain.Model
{
    public enum ComplexTourRequestStatus
    {
        OnHold = 0,   // Na čekanju
        Approved,     // Prihvaćen
        Invalid       // Nevažeći
    }

    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public int PartsCount { get; set; }
        public string Status { get; set; } = "OnHold";
        public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        public List<TourRequest> Parts { get; set; } = new List<TourRequest>();

        public ComplexTourRequest() { }

        // ---------------- ISerializable metode ----------------
        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TouristId.ToString(),
                PartsCount.ToString(),
                Status ?? "OnHold",
                CreatedAt,
                
                

                
                
                JsonSerializer.Serialize(Parts, new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } })

                //JsonSerializer.Serialize(Parts)
            };
        }

        public void FromCSV(string[] csvValues)
        {
            if (csvValues.Length < 6) return;

            Id = int.TryParse(csvValues[0], out int idVal) ? idVal : -1;
            TouristId = int.TryParse(csvValues[1], out int touristVal) ? touristVal : -1;
            PartsCount = int.TryParse(csvValues[2], out int partsVal) ? partsVal : 0;
            Status = csvValues[3];
            CreatedAt = csvValues[4];

            // Spajanje preostalih polja u jedan JSON string
            string jsonParts = csvValues[5];
            for (int i = 6; i < csvValues.Length; i++)
                jsonParts += "|" + csvValues[i];

            try
            {
            

                
                
                
                var options = new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                };

                Parts = JsonSerializer.Deserialize<List<TourRequest>>(jsonParts, options) ?? new List<TourRequest>();

                
                
                
                //Parts = JsonSerializer.Deserialize<List<TourRequest>>(jsonParts) ?? new List<TourRequest>();
            }
            catch
            {
                Parts = new List<TourRequest>();
            }
        }
    }
}
