using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Model
{
    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }

        public List<int> SingleRequests { get; set; }
        
        public TourRequestStatus Status { get; set; }

        public int TouristId { get; set; }

        public ComplexTourRequest()
        {
            SingleRequests = new List<int>();
            Status = TourRequestStatus.OnHold;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            SingleRequests = values[1].Split(',').Select(id => Convert.ToInt32(id)).ToList();
            Status = (TourRequestStatus)Convert.ToInt32(values[2]);
            TouristId = Convert.ToInt32(values[3]);
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                string.Join(",", SingleRequests),
                ((int)Status).ToString(),
                TouristId.ToString(),
            };

            return csvValues;
        }
    }
}