using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Services;
using BookingApp.Commands;
using BookingApp.ViewModels;
using System.Text;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Runtime.CompilerServices;

namespace BookingApp.ViewModels
{
    public class TourTrackingDto : ViewModelBase
    {
        private string _tourName;
        private string _currentKeyPoint;
        private int _maxVisitorCount;
        private List<Visitor> _visitors;

		private readonly TourService _tourService;
		private readonly VisitorService _visitorService;
		private readonly TourTrackingService _trackingService;

        public TourTrackingDto(int trackingId)
        {

			_tourService = new TourService();
			_visitorService = new VisitorService();
            _trackingService = new TourTrackingService();

			Initialize(trackingId);
		}

		private void Initialize(int trackingId)
		{
			TourTracking tr = _trackingService.GetById(trackingId);
            
			if (tr != null)
			{
				List<int> visitors = _trackingService.GetVisitorsIds(trackingId, tr.CurrentKeyPointName);
				Tour tour = _tourService.GetById(tr.TourId);
				if (tour != null)
				{
					TourName = tour.Name;
				}

				CurrentKeyPoint = tr.CurrentKeyPointName;
				MaxVisitorCount = tr.MaxVisitorCount;
				Visitors = _visitorService.GetAllByIds(visitors);
			}
		}

		public string TourName
        {
            get => _tourName;
            set => SetProperty(ref _tourName, value);
        }

        public string CurrentKeyPoint
        {
            get => _currentKeyPoint;
            set => SetProperty(ref _currentKeyPoint, value);
        }

        public int MaxVisitorCount
		{
            get => _maxVisitorCount;
            set => SetProperty(ref _maxVisitorCount, value);
        }

		public List<Visitor> Visitors
		{
			get => _visitors;
			set => SetProperty(ref _visitors, value);
		}



		protected override void OnPropertyChanged(string propertyName)
        {
            base.OnPropertyChanged(propertyName);
        }

        protected override bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value))
            {
                return false;
            }
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
