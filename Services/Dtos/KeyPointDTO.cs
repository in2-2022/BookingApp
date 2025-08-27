using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    public class KeyPointDTO 
    {
        public int Status { get; set; }
        public string Name { get; set; }
        public string KeyPoint { get; set; }
        public int VisitorCount { get; set; }

        public KeyPointDTO(KeyPoint keyPoint, int status)
        {
            KeyPoint = keyPoint.KeyPointName;
            Name = keyPoint.KeyPointName;
            Status = status;
            VisitorCount = keyPoint.CheckedVisitorsIds?.Count ?? 0;
        }
    }
}