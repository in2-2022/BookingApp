using BookingApp.Serializer;
using System;


namespace BookingApp.Model
{


    public class ManageRequest : ISerializable
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int AccommodationId { get; set; }
        public int GuestId { get; set; }
        public int OwnerId { get; set; }
        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public StatusType Status { get; set; }
        public enum StatusType
        {
            Accept, //0
            Decline,//1
            OnHold  //2
        }
        public string Comment { get; set; }

        public ManageRequest() { }

        public ManageRequest(int id, int reservationId, int accommodationId, int guestId, int ownerId, DateTime newStartDate, DateTime newEndDate, StatusType status, string comment)
        {
            Id = id;
            ReservationId = reservationId;
            AccommodationId = accommodationId;
            GuestId = guestId;
            OwnerId = ownerId;
            NewStartDate = newStartDate;
            NewEndDate = newEndDate;
            Status = status;
            Comment = comment;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            AccommodationId = int.Parse(values[2]);
            GuestId = int.Parse(values[3]);
            OwnerId = int.Parse(values[4]);
            NewStartDate = Convert.ToDateTime(values[5]);
            NewEndDate = Convert.ToDateTime(values[6]);
            Status = Enum.Parse<StatusType>(values[7]);
            Comment = values[8];
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
                AccommodationId.ToString(),
                GuestId.ToString(),
                OwnerId.ToString(),
                NewStartDate.ToString("yyyy-MM-dd"),
                NewEndDate.ToString("yyyy-MM-dd"),
                Status.ToString(),
                Comment
            };
        }
    }
}
