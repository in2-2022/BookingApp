using System;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class TouristNotification : ISerializable
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        
        public Tour RelatedTour { get; set; }
        
        public int RelatedTourId { get; set; }
        public string Message { get; set; }
        
        //public DateTime CreatedAt { get; set; } = DateTime.Now;


        // Implementacija interfejsa
        public string[] ToCSV()
        {
            return new string[] { Id.ToString(), TouristId.ToString(), RelatedTourId.ToString(), Message };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TouristId = int.Parse(values[1]);
            RelatedTourId = int.Parse(values[2]);
            Message = values[2];
        }
    }
}