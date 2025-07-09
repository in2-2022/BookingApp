using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xaml.Schema;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class TourReservation : ISerializable
    {
        public int Id { get; set; }
        public int TourRealizationId { get; set; }
        public int VisitorCount { get; set; }
        public List<int> VisitorsIds { get; set; }

        public int TouristId { get; set; }

        public TourReservation()
        {
            VisitorsIds = new List<int>();
        }

        public string[] ToCSV()
        {
            string visitorIds = string.Join(",", VisitorsIds);
            return new string[] { Id.ToString(), TourRealizationId.ToString(), VisitorCount.ToString(), visitorIds, TouristId.ToString() };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            TourRealizationId = Convert.ToInt32(values[1]);
            VisitorCount = Convert.ToInt32(values[2]);
            VisitorsIds = values[3].Split(',').Select(int.Parse).ToList();
            TouristId = Convert.ToInt32(values[4]);
        }

    }
}