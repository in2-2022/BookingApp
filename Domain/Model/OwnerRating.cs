using System;
using System.Collections.Generic;
using System.Linq;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model
{
    public class OwnerRating : ISerializable
    {

        public int Id { get; set; }
        public int OwnerId { get; set; }
        public int GuestId { get; set; }
        public int AccommodationId { get; set; }
        public int ReservationId { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerCorectness { get; set; }
        public string Comment { get; set; }
        public List<string> ImagePaths { get; set; } = new List<string>();
        public DateTime RatedAt { get; set; }

        public OwnerRating() { }

        public OwnerRating(int id, int ownerId, int guestId, int accommodationId, int reservationId, int cleanliness, int ownerCorectness, string comment, List<string> imagePaths, DateTime ratedAt)
        {
            Id = id;
            OwnerId = ownerId;
            GuestId = guestId;
            AccommodationId = accommodationId;
            ReservationId = reservationId;
            Cleanliness = cleanliness;
            OwnerCorectness = ownerCorectness;
            Comment = comment;
            ImagePaths = imagePaths;
            RatedAt = ratedAt;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                OwnerId.ToString(),
                GuestId.ToString(),
                AccommodationId.ToString(),
                ReservationId.ToString(),
                Cleanliness.ToString(),
                OwnerCorectness.ToString(),
                Comment,
                RatedAt.ToString("yyyy-MM-dd") 
            }.Concat(ImagePaths).ToArray();
        }

        public void FromCSV(string[] values)
        {
            if (values.Length < 8)
            {
                throw new ArgumentException("Invalid number of values for OwnerRating.");
            }
            Id = int.Parse(values[0]);
            OwnerId = int.Parse(values[1]);
            GuestId = int.Parse(values[2]);
            AccommodationId = int.Parse(values[3]);
            ReservationId = int.Parse(values[4]);
            Cleanliness = int.Parse(values[5]);
            OwnerCorectness = int.Parse(values[6]);
            Comment = values[7];
            RatedAt = DateTime.Parse(values[8]);
            // Extract image paths if they exist
            ImagePaths.Clear();
            for (int i = 8; i < values.Length; i++)
            {
                ImagePaths.Add(values[i]);
            }
        }
    }
}
