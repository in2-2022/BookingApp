using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Model
{
    public class Reservation : ISerializable
    {

        public int Id { get; set; }
        public int AccommodationId { get; set; }
        public int GuestId { get; set; }
        public int NumberOfGuests { get; set; }
        public int NumberOfNights { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate => CheckInDate.AddDays(NumberOfNights);   //automatically calculated property
        //public string RejectionReason { get; set; }
        public bool HasDateChangeRequest { get; set; }
        public int? GuestRatingId { get; set; }
        
        //dodato
        public bool IsCanceled { get; set; } = false;

        public Reservation(int id, int accommodationId, int guestId, int numberOfGuests, int numberOfNights, DateTime checkInDate, /*string rejectionReason,*/ bool hasDateChangeRequest, int guestRatingId)
        {
            Id = id;
            AccommodationId = accommodationId;
            GuestId = guestId;
            NumberOfGuests = numberOfGuests;
            NumberOfNights = numberOfNights;
            CheckInDate = checkInDate;
            //RejectionReason = rejectionReason;
            HasDateChangeRequest = hasDateChangeRequest;
            GuestRatingId = guestRatingId;
        }

        public Reservation(){}

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                AccommodationId.ToString(),
                GuestId.ToString(),
                NumberOfGuests.ToString(),
                NumberOfNights.ToString(),
                CheckInDate.ToString("yyyy-MM-dd"),
                CheckOutDate.ToString("yyyy-MM-dd"),
                //RejectionReason,
                HasDateChangeRequest.ToString(),
                GuestRatingId.HasValue ? GuestRatingId.Value.ToString() : "",
                IsCanceled.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            if (values.Length != 10)
            {
                throw new ArgumentException("Invalid number of values for Reservation.");
            }
            Id = int.Parse(values[0]);
            AccommodationId = int.Parse(values[1]);
            GuestId = int.Parse(values[2]);
            NumberOfGuests = int.Parse(values[3]);
            NumberOfNights = int.Parse(values[4]);
            CheckInDate = DateTime.Parse(values[5]);
            //CheckOutDate = DateTime.Parse(values[6]); //SAM SE RACUNA
            //RejectionReason = values[7];
            HasDateChangeRequest = bool.Parse(values[7]);
            GuestRatingId = string.IsNullOrEmpty(values[8]) ? (int?)null : int.Parse(values[8]);
            IsCanceled = bool.Parse(values[9]);
        }

    }
}
