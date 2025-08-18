using BookingApp.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels
{
    public class TourTrackingViewModel : ViewModelBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public int NumberOfVisitors { get; set; }

        public Tour Tour { get; set; }
        
        public TourTracking Realization { get; set; }

        private string _image;
        public string Image
        {
            get { return _image; }
            set
            {
                _image = value;
                OnPropertyChanged();
            }
        }

        public string Location { get; set; }


        public ObservableCollection<KeyPointDTO> KeyPoints { get; set; }

        public int Status { get; set; }

        public string DateShow => StartTime.ToString("dd.MM.yyyy.-HH:mm");

        private readonly TourTrackingService _TourTrackingService;

        private readonly TourService _tourService;

        public TourTrackingViewModel(int id, string name, DateTime startTime, int numberOfVisitors)
        {
            Id = id;
            Name = name;
            StartTime = startTime;
            NumberOfVisitors = numberOfVisitors;
        }

        public TourTrackingViewModel(TourTracking realization)
        {
            _TourTrackingService = new TourTrackingService();
            _tourService = new TourService();

            Tour = _tourService.GetById(realization.TourId);

            Realization = realization;

            Image = Tour.Images[0];

            Location = Tour.Location.FullLocation;

            List<KeyPoint> keyPoints = Realization.KeyPoints;
            KeyPoints = new ObservableCollection<KeyPointDTO>(keyPoints.Select(t => new KeyPointDTO(t, _TourTrackingService.GetKeyPointStatus(realization, t))));

            StartTime = realization.StartDateTime;
           

        }
    }
}
