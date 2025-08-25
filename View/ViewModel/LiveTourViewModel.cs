using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace BookingApp.ViewModels
{
    internal class LiveTourViewModel
    {
        public ObservableCollection<TourTrackingViewModel> Tours { get; set; }

        private readonly TourTrackingService _trackingService;
        private readonly TourService _tourService;

        public LiveTourViewModel()
        {
            _trackingService = new TourTrackingService();
            _tourService = new TourService();

            Tours = new ObservableCollection<TourTrackingViewModel>();

            var todaysTours = _trackingService.GetByDate(DateTime.Now)
                .Where(tracking => 
                    tracking.StartDateTime.Date == DateTime.Now.Date && 
                    tracking.StartVisitorsIds.Count > 0)               
                .ToList();

            foreach (var tracking in todaysTours)
            {
                var tour = _tourService.GetById(tracking.TourId);
                if (tour != null)
                {
                    Tours.Add(new TourTrackingViewModel(
                        tracking.Id,
                        tour.Name,
                        tracking.StartDateTime,
                        tracking.StartVisitorsIds.Count
                    ));
                }
            }
        }
    }
}