using BookingApp.Domain.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using System.Reflection;
using BookingApp.Model;
using System.ComponentModel;


namespace BookingApp.ViewModels
{
    public class TourRequestFilter
    {
        public string Location { get; set; }
        public int? Language { get; set; }
        public int? MaxNumberOfTourists { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public TourRequestFilter(string location, int? language, int? maxNumberOfTourists, DateTime? earliestDate, DateTime? latestDate)
        {
            Location = location;
            Language = language;
            MaxNumberOfTourists = maxNumberOfTourists;
            StartDate = earliestDate;
            EndDate = latestDate;
        }
    }


    internal class TourRequestsApprovalViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TourRequestViewModel> TourRequests { get; set; }
        private TourRequestService _tourRequestService;

        public List<String> ComplexTourRequests { get; set; }

        private List<DateTime> _unavailableDates;
        public List<DateTime> UnavailableDates
        {
            get => _unavailableDates;
            set
            {
                _unavailableDates = value;
                OnPropertyChanged(nameof(UnavailableDates));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public DateTime FirstDate { get; set; }
        public DateTime LastDate { get; set; }

        public int RequestId { get; set; }

        public TourRequestsApprovalViewModel()
        {
            TourRequests = new ObservableCollection<TourRequestViewModel>();
            _tourRequestService = new TourRequestService();
            GetAllApprovableRequests();
        }

        public void GetAllApprovableRequests()
        {
            foreach(var request in _tourRequestService.GetAllApprovable())
            {
                TourRequests.Add(new TourRequestViewModel(request.Id, request.Location, request.EarliestDate,
                                                          request.LatestDate, request.Language,
                                                          request.Tourists.Count()));                                                         
            }
        }

        public void FilterTourRequests(TourRequestFilter filter)
        {
            var requests = _tourRequestService.GetAllApprovable();

            requests = ApplyLocationFilter(requests, filter.Location);
            requests = ApplyLanguageFilter(requests, filter.Language);
            requests = ApplyTouristNumberFilter(requests, filter.MaxNumberOfTourists);
            requests = ApplyDateFilter(requests, filter.StartDate, filter.EndDate);

            TourRequests.Clear();
            foreach (var request in requests)
            {
                TourRequests.Add(new TourRequestViewModel(request.Id, request.Location, request.EarliestDate,
                                                          request.LatestDate, request.Language,
                                                          request.Tourists.Count()));
            }
        }

        private List<TourRequest> ApplyLocationFilter(List<TourRequest> requests, string location)
        {
            return string.IsNullOrEmpty(location) ? requests : requests.Where(r => r.Location.ToString() == location).ToList();
        }

        private List<TourRequest> ApplyLanguageFilter(List<TourRequest> requests, int? language)
        {
            return !language.HasValue ? requests : requests.Where(r => Convert.ToInt32(r.Language) == language.Value).ToList();
        }

        private List<TourRequest> ApplyTouristNumberFilter(List<TourRequest> requests, int? maxNumberOfTourists)
        {
            return !maxNumberOfTourists.HasValue ? requests : requests.Where(r => r.Tourists.Count() <= maxNumberOfTourists.Value).ToList();
        }

        private List<TourRequest> ApplyDateFilter(List<TourRequest> requests, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                requests = requests.Where(r => r.EarliestDate >= startDate.Value).ToList();

            if (endDate.HasValue)
                requests = requests.Where(r => r.LatestDate <= endDate.Value).ToList();

            return requests;
        }

        // New method that accepts DateTime instead of just Date
        public void ApproveRequestWithDateTime(DateTime selectedDateTime)
        {
            // Use the existing Approve method from your service
            // The selectedDateTime contains both date and time information
            // You can store this information or pass just the date depending on your needs
            _tourRequestService.Approve(RequestId);
            
            // If you need to store the specific time, you could add additional logic here
            // For example, update a separate field or table with the scheduled time
            
            // Refresh the list after approval
            TourRequests.Clear();
            GetAllApprovableRequests();
        }

        // Keep the old method for backward compatibility
        public void ApproveRequestWithDate(DateTime selectedDate)
        {
            // Convert date to DateTime with default time (e.g., 9:00 AM)
            DateTime defaultDateTime = selectedDate.Date.AddHours(9);
            ApproveRequestWithDateTime(defaultDateTime);
        }

        public void CheckAvailableDates(int id)
        {
            RequestId = id;
            UnavailableDates = _tourRequestService.GetAllApprovedDates();
            FirstDate = _tourRequestService.GetById(id).EarliestDate;
            LastDate = _tourRequestService.GetById(id).LatestDate;
        }
    }
}