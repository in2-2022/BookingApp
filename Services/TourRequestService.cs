using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class TourRequestService
{
    private readonly ITourRequestRepository _repository;
    private readonly TourTrackingService _tourTrackingService;
    private readonly TourService _tourService;
    
    public TourRequestService()
    {
        _repository = Injector.CreateInstance<ITourRequestRepository>();
        _tourTrackingService = new TourTrackingService();
        _tourService = new TourService();
    }

    public List<TourRequest> GetAll()
    {
        return _repository.GetAll();
    }

    public TourRequest GetById(int id)
    {
        return _repository.GetById(id);
    }

    public List<TourRequest> GetByTouristId(int touristId)
    {
        return _repository.GetByTouristId(touristId);
    }

    public List<TourRequest> GetByStatus(TourRequestStatus status)
    {
        return _repository.GetByStatus(status);
    }

    public void Create(TourRequest request)
    {
        _repository.Add(request);
    }

    public void Update(TourRequest request)
    {
        _repository.Update(request);
    }

    public void Delete(TourRequest request)
    {
        _repository.Delete(request);
    }

    // Filter tour requests with multiple criteria
    public List<TourRequest> GetFilteredRequests(
        string location = null, 
        int? numberOfTourists = null, 
        string language = null, 
        DateTime? startDate = null, 
        DateTime? endDate = null)
    {
        var requests = _repository.GetByStatus(TourRequestStatus.OnHold);

        if (!string.IsNullOrEmpty(location))
        {
            var parts = location.Split(',');
            if (parts.Length == 2)
            {
                var city = parts[0].Trim();
                var country = parts[1].Trim();
                requests = requests.Where(r => 
                    r.City.Equals(city, StringComparison.OrdinalIgnoreCase) && 
                    r.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        if (numberOfTourists.HasValue)
        {
            requests = requests.Where(r => r.PeopleCount == numberOfTourists.Value).ToList();
        }

        if (!string.IsNullOrEmpty(language))
        {
            requests = requests.Where(r => 
                r.Language.Equals(language, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (startDate.HasValue && endDate.HasValue)
        {
            requests = requests.Where(r => 
                (r.StartDate <= endDate.Value && r.EndDate >= startDate.Value))
                .ToList();
        }

        return requests;
    }

    // Check if ALL guides are free at a specific date and time
    public List<TourRequest> GetApprovableRequests(DateTime selectedDateTime, double durationInHours)
    {
        var pendingRequests = _repository.GetByStatus(TourRequestStatus.OnHold);
        var approvableRequests = new List<TourRequest>();

        foreach (var request in pendingRequests)
        {
            // Check if selected date is within the request's date range
            if (selectedDateTime.Date >= request.StartDate.Date && selectedDateTime.Date <= request.EndDate.Date)
            {
                // Check if any guide is free at this time
                if (IsGuideFree(selectedDateTime, durationInHours))
                {
                    approvableRequests.Add(request);
                }
            }
        }

        return approvableRequests;
    }

    // Check if any guide is free at the specified time by checking all scheduled tours
    private bool IsGuideFree(DateTime startDateTime, double durationInHours)
    {
        // Get all trackings (both active and scheduled)
        var allTrackings = _tourTrackingService.GetAll();
        var endDateTime = startDateTime.AddHours(durationInHours);

        foreach (var tracking in allTrackings)
        {
            // Get tour duration
            var tour = _tourService.GetById(tracking.TourId);
            if (tour == null) continue;

            var trackingEnd = tracking.StartDateTime.AddHours(tour.DurationInHours);

            // Check for time overlap: tours overlap if one starts before the other ends
            bool hasOverlap = tracking.StartDateTime < endDateTime && trackingEnd > startDateTime;

            if (hasOverlap)
            {
                return false; // Guide is busy with another tour
            }
        }

        return true; // All guides are free
    }

    // Approve request with selected date/time and check guide availability
    public bool ApproveTourRequest(int requestId, DateTime selectedDateTime, double durationInHours, 
        Tour createdTour = null)
    {
        var request = _repository.GetById(requestId);
        if (request == null || request.Status != TourRequestStatus.OnHold)
        {
            return false;
        }

        // Verify selected date is within request range
        if (selectedDateTime.Date < request.StartDate.Date || selectedDateTime.Date > request.EndDate.Date)
        {
            return false;
        }

        // Check if guide is free
        if (!IsGuideFree(selectedDateTime, durationInHours))
        {
            return false; // Guide is not available
        }

        // Approve the request
        request.Status = TourRequestStatus.Approved;
        _repository.Update(request);
        
        return true;
    }

    public void InvalidateRequest(int requestId)
    {
        var request = _repository.GetById(requestId);
        if (request != null)
        {
            request.Status = TourRequestStatus.Invalid;
            _repository.Update(request);
        }
    }

    public List<string> GetAllLocations()
    {
        var requests = GetAllTourRequests();
        return requests
            .Select(r => $"{r.City}, {r.Country}")
            .Distinct()
            .OrderBy(loc => loc)
            .ToList();
    }

    public List<string> GetAllLanguages()
    {
        var requests = GetAllTourRequests();
        return requests
            .Select(r => r.Language)
            .Distinct()
            .OrderBy(lang => lang)
            .ToList();
    }

    public List<int> GetAvailableYears()
    {
        var requests = GetAllTourRequests();
        return requests
            .SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year })
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();
    }

    private List<TourRequest> GetAllTourRequests()
    {
        return _repository.GetAll();
    }

    private List<TourRequest> GetByLocation(string location)
    {
        var allRequests = GetAllTourRequests();
        return allRequests
            .Where(r => $"{r.City}, {r.Country}" == location)
            .ToList();
    }

    private List<TourRequest> GetByLanguage(string language)
    {
        var allRequests = GetAllTourRequests();
        return allRequests
            .Where(r => r.Language == language)
            .ToList();
    }

    private List<TourRequest> GetByYear(int year)
    {
        var allRequests = GetAllTourRequests();
        return allRequests
            .Where(r => r.StartDate.Year == year || r.EndDate.Year == year)
            .ToList();
    }

    private List<TourRequest> GetByMonth(int month, int year)
    {
        var allRequests = GetAllTourRequests();
        return allRequests
            .Where(r => (r.StartDate.Year == year && r.StartDate.Month == month) ||
                       (r.EndDate.Year == year && r.EndDate.Month == month) ||
                       (r.StartDate.Year == year && r.EndDate.Year == year && 
                        r.StartDate.Month <= month && r.EndDate.Month >= month))
            .ToList();
    }

    private List<TourRequest> GetFilteredRequests(string location = null, string language = null, int? year = null)
    {
        var allRequests = GetAllTourRequests();
        
        if (!string.IsNullOrEmpty(location))
        {
            allRequests = allRequests
                .Where(r => $"{r.City}, {r.Country}" == location)
                .ToList();
        }
        
        if (!string.IsNullOrEmpty(language))
        {
            allRequests = allRequests
                .Where(r => r.Language == language)
                .ToList();
        }

        if (year.HasValue)
        {
            allRequests = allRequests
                .Where(r => r.StartDate.Year == year.Value || r.EndDate.Year == year.Value)
                .ToList();
        }

        return allRequests;
    }

    private TourRequestStatisticsDto GetFilteredRequestStatistics(List<TourRequest> filteredRequests, 
        string location, string language, int? year)
    {
        var stats = new TourRequestStatisticsDto
        {
            Location = location ?? "All Locations",
            Language = language ?? "All Languages",
            Year = year ?? 0,
            TotalRequests = filteredRequests.Count
        };

        if (year.HasValue)
        {
            for (int month = 1; month <= 12; month++)
            {
                var count = filteredRequests
                    .Count(r => (r.StartDate.Year == year.Value && r.StartDate.Month == month) ||
                               (r.EndDate.Year == year.Value && r.EndDate.Month == month) ||
                               (r.StartDate.Year == year.Value && r.EndDate.Year == year.Value && 
                                r.StartDate.Month <= month && r.EndDate.Month >= month));
                
                if (count > 0)
                {
                    stats.MonthlyStats[month] = count;
                }
            }
        }
        else
        {
            var years = filteredRequests
                .SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year })
                .Distinct()
                .OrderBy(y => y);

            foreach (var y in years)
            {
                var count = filteredRequests
                    .Count(r => r.StartDate.Year == y || r.EndDate.Year == y);
                
                stats.YearlyStats[y] = count;
            }
        }

        return stats;
    }


    public TourRequestStatisticsDto GetTourRequestStatistics(string location = null, string language = null, int? year = null)
    {

        var filteredRequests = GetFilteredRequests(location, language, year);
        

        var statistics = GetFilteredRequestStatistics(filteredRequests, location, language, year);
        
        return statistics;
    }

    public string GetMostWantedLocation()
    {
        var oneYearAgo = DateTime.Now.AddYears(-1);
        var recentRequests = GetAllTourRequests()
            .Where(r => r.StartDate >= oneYearAgo || r.EndDate >= oneYearAgo)
            .ToList();

        if (!recentRequests.Any())
            return null;

        var locationCounts = recentRequests
            .GroupBy(r => $"{r.City}, {r.Country}")
            .Select(g => new { Location = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        return locationCounts?.Location;
    }

    public string GetMostWantedLanguage()
    {
        var oneYearAgo = DateTime.Now.AddYears(-1);
        var recentRequests = GetAllTourRequests()
            .Where(r => r.StartDate >= oneYearAgo || r.EndDate >= oneYearAgo)
            .ToList();

        if (!recentRequests.Any())
            return null;

        var languageCounts = recentRequests
            .GroupBy(r => r.Language)
            .Select(g => new { Language = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        return languageCounts?.Language;
    }
}