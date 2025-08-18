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

        private readonly TourTrackingService _realizationService;
        private readonly TourService _tourService;

        public LiveTourViewModel()
        {
            _realizationService = new TourTrackingService();
            _tourService = new TourService();

            Tours = new ObservableCollection<TourTrackingViewModel>();

            _realizationService.GetByDate(DateTime.Now).ForEach(realization =>
                Tours.Add(new TourTrackingViewModel(
                    realization.Id,
                    _tourService.GetById(realization.TourId).Name,
                    realization.StartDateTime,
                    realization.StartVisitorsIds.Count()
                ))
            );
        }


    }
}