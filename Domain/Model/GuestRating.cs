using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Model
{
    public class GuestRating : ISerializable
    {
        public int Id { get; set; } 
        public int GuestId {  get; set; }
        public int OwnerId { get; set; }    
        public int Cleanliness { get; set; }
        public int Rules { get; set; }
        public string Comment { get; set; }
        public DateTime CreationTime { get; set; }
        public int AccommodationId { get; set; }
        public int ReservationId { get; set; }


        public GuestRating(){}

        public GuestRating(int ownerid, int guestid, int cleanliness, int rules, string comment, DateTime creationTime,  int accommodationId, int reservationId)
        {
            GuestId = guestid;
            OwnerId = ownerid;
            Cleanliness = cleanliness;
            Rules = rules;
            Comment = comment;
            CreationTime = creationTime;
            AccommodationId = accommodationId;
            ReservationId = reservationId;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            GuestId = Convert.ToInt32(values[1]);
            OwnerId = Convert.ToInt32(values[2]);
            Cleanliness = Convert.ToInt32(values[3]);
            Rules = Convert.ToInt32(values[4]);
            Comment = string.Join(" ", values[5].Split(' '));
            CreationTime = DateTime.Parse(values[6]);
            AccommodationId = Convert.ToInt32(values[7]);
            ReservationId = Convert.ToInt32(values[8]);
        }

        public string[] ToCSV()
        {
            List<string> csvValues = new List<string>()
            {
                Id.ToString(),
                GuestId.ToString(),
                OwnerId.ToString(),
                Cleanliness.ToString(),
                Rules.ToString(),
                Comment,
                CreationTime.ToString("yyyy-MM-dd"),
                AccommodationId.ToString(),
                ReservationId.ToString()
            };

            return csvValues.ToArray();

        }
    }
}