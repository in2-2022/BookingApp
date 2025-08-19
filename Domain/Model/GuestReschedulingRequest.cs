using System;
using System.Runtime.Serialization;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model
{
    public class GuestReschedulingRequest : ISerializable
    {

        public int Id { get; set; }
        public int GuestId { get; set; }
        public int OwnerId { get; set; }
        public int ReservationId { get; set; }
        public int AccommodationId { get; set; }
        public DateTime OldStartDate { get; set; }
        public DateTime OldEndDate { get; set; }
        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public StatusType Status { get; set; }
        public enum StatusType
        {
            Accepted, //0
            Declined,//1
            OnHold  //2
        }
        public string OwnersComment { get; set; }
        //public bool IsReadByGuest { get; set; } // za notifikacije
        public DateTime SentAt { get; set; }
        
        public GuestReschedulingRequest(int id, int guestId, int ownerId, int reservationId, int accommodationId, DateTime oldStartDate, DateTime oldEndDate, DateTime newStartDate, DateTime newEndDate, StatusType status, string ownersComment, DateTime sentAt)
        {
            Id = id;
            GuestId = guestId;
            OwnerId = ownerId;
            ReservationId = reservationId;
            AccommodationId = accommodationId;
            OldStartDate = oldStartDate;
            OldEndDate = oldEndDate;
            NewStartDate = newStartDate;
            NewEndDate = newEndDate;
            Status = status;
            OwnersComment = ownersComment;
            SentAt = sentAt;
        }
        
        public GuestReschedulingRequest(){}

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                GuestId.ToString(),
                OwnerId.ToString(),
                ReservationId.ToString(),
                AccommodationId.ToString(),
                OldStartDate.ToString("yyyy-MM-dd"),
                OldEndDate.ToString("yyyy-MM-dd"),
                NewStartDate.ToString("yyyy-MM-dd"),
                NewEndDate.ToString("yyyy-MM-dd"),
                Status.ToString(),
                OwnersComment,
                SentAt.ToString("yyyy-MM-dd")
            };
        }

        public void FromCSV(string[] values)
        {
            if (values.Length < 12)
            {
                throw new ArgumentException("Invalid number of values for ReschedulingRequest.");
            }
            
            Id = int.Parse(values[0]);
            GuestId = int.Parse(values[1]);
            OwnerId = int.Parse(values[2]);
            ReservationId = int.Parse(values[3]);
            AccommodationId = int.Parse(values[4]);
            OldStartDate = DateTime.Parse(values[5]);
            OldEndDate = DateTime.Parse(values[6]);
            NewStartDate = DateTime.Parse(values[7]);
            NewEndDate = DateTime.Parse(values[8]);
            Status = Enum.Parse<StatusType>(values[9]);
            OwnersComment = values[10];
            SentAt = DateTime.Parse(values[11]);
        }
        
    }
}