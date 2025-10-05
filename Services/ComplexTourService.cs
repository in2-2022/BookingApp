using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Services
{
    public class TimeSlot
    {
        public DateTime DateTime { get; set; }
        public string TimeString => DateTime.ToString("dd.MM.yyyy HH:mm");
        
        public TimeSlot(DateTime dateTime)
        {
            DateTime = dateTime;
        }
    }

    public class SegmentWithSlots
    {
        public TourRequest Segment { get; set; }
        public List<TimeSlot> AvailableSlots { get; set; }
        
        public SegmentWithSlots()
        {
            AvailableSlots = new List<TimeSlot>();
        }
    }

    public class ComplexTourService
    {
        private readonly IComplexTourRequestRepository _complexTourRepo;
        private readonly ITourRequestRepository _tourRequestRepo;
        private readonly ITourTrackingRepository _tourTrackingRepo;
        
        private readonly int[] _timeSlotHours = { 10, 12, 14, 16, 18 };

        // Track which complex tours have been accepted in this session
        private static HashSet<int> _acceptedComplexTourIds = new HashSet<int>();

        public ComplexTourService()
        {
            _complexTourRepo = Injector.CreateInstance<IComplexTourRequestRepository>();
            _tourRequestRepo = Injector.CreateInstance<ITourRequestRepository>();
            _tourTrackingRepo = Injector.CreateInstance<ITourTrackingRepository>();
        }

        public List<SegmentWithSlots> GetApprovableDates(int complexTourId)
        {
            var complexTour = _complexTourRepo.GetById(complexTourId);
            if (complexTour == null)
                return new List<SegmentWithSlots>();

            // Check if this complex tour has been accepted in this session
            if (_acceptedComplexTourIds.Contains(complexTourId))
            {
                return new List<SegmentWithSlots>();
            }

            var result = new List<SegmentWithSlots>();
            var alreadyAcceptedSlots = GetAcceptedSegmentSlots(complexTourId);

            foreach (var segmentId in complexTour.SingleRequests)
            {
                var segment = _tourRequestRepo.GetById(segmentId);
                if (segment == null || segment.Status == TourRequestStatus.Approved)
                    continue;

                var segmentWithSlots = new SegmentWithSlots
                {
                    Segment = segment,
                    AvailableSlots = CalculateAvailableSlots(segment, alreadyAcceptedSlots)
                };

                result.Add(segmentWithSlots);
            }

            return result;
        }

        private List<TimeSlot> CalculateAvailableSlots(TourRequest segment, List<DateTime> acceptedSlots)
        {
            var availableSlots = new List<TimeSlot>();
            var currentDate = segment.StartDate.Date;

            while (currentDate <= segment.EndDate.Date)
            {
                foreach (var hour in _timeSlotHours)
                {
                    var slotDateTime = currentDate.AddHours(hour);
                    
                    if (slotDateTime < DateTime.Now)
                        continue;

                    if (IsSlotConflicting(slotDateTime, acceptedSlots))
                        continue;

                    if (CheckIfGuideIsFree(slotDateTime))
                    {
                        availableSlots.Add(new TimeSlot(slotDateTime));
                    }
                }

                currentDate = currentDate.AddDays(1);
            }

            return availableSlots;
        }

        private bool IsSlotConflicting(DateTime slot, List<DateTime> acceptedSlots)
        {
            foreach (var accepted in acceptedSlots)
            {
                var timeDiff = Math.Abs((slot - accepted).TotalHours);
                if (timeDiff < 2.0)
                    return true;
            }

            return false;
        }

        private bool CheckIfGuideIsFree(DateTime slot)
        {
            var activeTours = _tourTrackingRepo.GetByDate(slot.Date);
            
            var conflictingTours = activeTours.Where(t => 
                t.StartDateTime.Hour == slot.Hour && 
                t.StartDateTime.Date == slot.Date
            ).ToList();

            return conflictingTours.Count == 0;
        }

        private List<DateTime> GetAcceptedSegmentSlots(int complexTourId)
        {
            var complexTour = _complexTourRepo.GetById(complexTourId);
            if (complexTour == null)
                return new List<DateTime>();

            var acceptedSlots = new List<DateTime>();

            foreach (var segmentId in complexTour.SingleRequests)
            {
                var segment = _tourRequestRepo.GetById(segmentId);
                if (segment != null && segment.Status == TourRequestStatus.Approved)
                {
                    var trackings = _tourTrackingRepo.GetAll()
                        .Where(t => t.TourId == segmentId)
                        .ToList();

                    foreach (var tracking in trackings)
                    {
                        acceptedSlots.Add(tracking.StartDateTime);
                    }
                }
            }

            return acceptedSlots;
        }

        public bool ApproveComplexTour(int segmentId, DateTime selectedSlot, int guideId)
        {
            var segment = _tourRequestRepo.GetById(segmentId);
            if (segment == null || segment.Status == TourRequestStatus.Approved)
                return false;

            var complexTour = FindComplexTourBySegment(segmentId);
            if (complexTour == null)
                return false;

            // Check if this complex tour has already been accepted in this session
            if (_acceptedComplexTourIds.Contains(complexTour.Id))
                return false;

            var acceptedSlots = GetAcceptedSegmentSlots(complexTour.Id);
            if (IsSlotConflicting(selectedSlot, acceptedSlots))
                return false;

            var tour = CreateTourFromSegment(segment, selectedSlot, guideId);
            
            var keyPointsList = segment.Description?.Split(';')
                .Select(kp => kp.Trim())
                .Where(kp => !string.IsNullOrEmpty(kp))
                .ToList() ?? new List<string>();
            
            if (keyPointsList.Count == 0)
            {
                keyPointsList = new List<string> { "Start Point", "Main Attraction", "End Point" };
            }
            
            var keyPoints = keyPointsList
                .Select(kp => new BookingApp.Model.KeyPoint(kp))
                .ToList();

            var tracking = new TourTracking(
                tour.Id,
                segment.PeopleCount,
                false,
                keyPoints,
                keyPoints[0].KeyPointName,
                selectedSlot,
                new List<int>()
            );

            tracking = _tourTrackingRepo.Save(tracking);

            if (tracking != null)
            {
                segment.Status = TourRequestStatus.Approved;
                _tourRequestRepo.Update(segment);

                // Mark this complex tour as accepted in this session
                _acceptedComplexTourIds.Add(complexTour.Id);

                UpdateComplexTourStatus(complexTour.Id);

                return true;
            }

            return false;
        }

        private Tour CreateTourFromSegment(TourRequest segment, DateTime startTime, int guideId)
        {
            var tourService = new TourService();
            
            var tour = new Tour
            {
                Name = $"Complex Tour Segment - {segment.City}",
                Location = new Location(segment.City, segment.Country),
                Description = segment.Description,
                Language = ParseLanguage(segment.Language),
                MaxNumberOfTourists = segment.PeopleCount,
                KeyPoints = new List<string> { "Start Point", "End Point" },
                StartDateTime = new List<DateTime> { startTime },
                DurationInHours = 2.0,
                Images = new List<string>()
            };

            tourService.AddTour(tour);
            
            var savedTour = tourService.GetByName(tour.Name);
            return savedTour ?? tour;
        }

        private ComplexTourRequest FindComplexTourBySegment(int segmentId)
        {
            var allComplexTours = _complexTourRepo.GetAll();
            return allComplexTours.FirstOrDefault(ct => ct.SingleRequests.Contains(segmentId));
        }

        private void UpdateComplexTourStatus(int complexTourId)
        {
            var complexTour = _complexTourRepo.GetById(complexTourId);
            if (complexTour == null)
                return;

            var allApproved = true;
            foreach (var segmentId in complexTour.SingleRequests)
            {
                var segment = _tourRequestRepo.GetById(segmentId);
                if (segment == null || segment.Status != TourRequestStatus.Approved)
                {
                    allApproved = false;
                    break;
                }
            }

            if (allApproved)
            {
                complexTour.Status = TourRequestStatus.Approved;
                _complexTourRepo.Update(complexTour);
            }
        }

        private Language ParseLanguage(string languageStr)
        {
            if (Enum.TryParse<Language>(languageStr, true, out var language))
                return language;
            return Language.English;
        }

        public List<ComplexTourRequest> GetPendingComplexTours()
        {
            var allPending = _complexTourRepo.GetByStatus(TourRequestStatus.OnHold);
            
            // Filter out complex tours that have been accepted in this session
            return allPending
                .Where(ct => !_acceptedComplexTourIds.Contains(ct.Id))
                .ToList();
        }

        // Method to clear session data when guide logs out or session ends
        public static void ClearSessionData()
        {
            _acceptedComplexTourIds.Clear();
        }
    }
}