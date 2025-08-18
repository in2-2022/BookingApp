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
    internal class TourCancellationViewModel : ViewModelBase
    {
        private readonly TourTrackingService _tourTrackingService;


        private readonly GuideService _guideService;

        public ObservableCollection<TourTracking> TourTrackings { get; set; }

        public TourCancellationViewModel()
        {
            _tourTrackingService = new TourTrackingService();
            _guideService = new GuideService();
            ShowTours();
        }

        public void ShowTours()
        {
            TourTrackings = new ObservableCollection<TourTracking>(_tourTrackingService.GetCancellableTours());
        }

        public void CancelTour(TourTracking Tracking)
        {
         
            _tourTrackingService.Delete(Tracking);
            TourTrackings.Remove(Tracking);
        }

    }
}