using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    internal class TourRequestViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public Language Language { get; set; }
        public Location Location { get; set; }
        public List<int> Tourists { get; set; }
        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }
        public int NumberOfTourists { get; set; }

        public TourRequestViewModel(string description, Language language, Location location, List<int> tourists, DateTime earliestDate, DateTime latestDate)
        {
            Description = description;
            Language = language;
            Location = location;
            Tourists = tourists;
            EarliestDate = earliestDate;
            LatestDate = latestDate;
        }

        public TourRequestViewModel(int id, Location location, DateTime earliestDate, DateTime lastDate, Language language, int numberOfTourists)
        {
            Id = id;
            Location = location;
            EarliestDate = earliestDate;
            LatestDate = lastDate;
            NumberOfTourists = numberOfTourists;
            Language = language;
        }
    }
}