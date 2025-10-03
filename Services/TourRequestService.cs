using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using BookingApp.Services.Dtos;

namespace BookingApp.Services;

public class TourRequestService
{
    private readonly ITourRequestRepository _repository;
    
    public TourRequestService()
    {
        _repository = Injector.CreateInstance<ITourRequestRepository>();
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

    public void ApproveRequest(int requestId)
    {
        var request = _repository.GetById(requestId);
        if (request != null)
        {
            request.Status = TourRequestStatus.Approved;
            _repository.Update(request);
        }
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

    // Statistics methods for guides
    
    public List<string> GetAllLocations()
    {
        var requests = _repository.GetAll();
        return requests
            .Select(r => $"{r.City}, {r.Country}")
            .Distinct()
            .OrderBy(loc => loc)
            .ToList();
    }

    public List<string> GetAllLanguages()
    {
        var requests = _repository.GetAll();
        return requests
            .Select(r => r.Language)
            .Distinct()
            .OrderBy(lang => lang)
            .ToList();
    }

    public TourRequestStatisticsDto GetStatistics(string location = null, string language = null, int? year = null)
    {
        var allRequests = _repository.GetAll();
        
        // Filter by location if specified
        if (!string.IsNullOrEmpty(location))
        {
            allRequests = allRequests
                .Where(r => $"{r.City}, {r.Country}" == location)
                .ToList();
        }
        
        // Filter by language if specified
        if (!string.IsNullOrEmpty(language))
        {
            allRequests = allRequests
                .Where(r => r.Language == language)
                .ToList();
        }

        var stats = new TourRequestStatisticsDto
        {
            Location = location ?? "All Locations",
            Language = language ?? "All Languages",
            Year = year ?? 0,
            TotalRequests = allRequests.Count
        };

        if (year.HasValue)
        {
            // Monthly statistics for specific year
            var yearRequests = allRequests
                .Where(r => r.StartDate.Year == year.Value || r.EndDate.Year == year.Value)
                .ToList();

            for (int month = 1; month <= 12; month++)
            {
                var count = yearRequests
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
            // Yearly statistics
            var years = allRequests
                .SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year })
                .Distinct()
                .OrderBy(y => y);

            foreach (var y in years)
            {
                var count = allRequests
                    .Count(r => r.StartDate.Year == y || r.EndDate.Year == y);
                
                stats.YearlyStats[y] = count;
            }
        }

        return stats;
    }

    public List<int> GetAvailableYears()
    {
        var requests = _repository.GetAll();
        return requests
            .SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year })
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();
    }

    // NEW METHODS for most wanted location and language
    
    public string GetMostWantedLocation()
    {
        var oneYearAgo = DateTime.Now.AddYears(-1);
        var recentRequests = _repository.GetAll()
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
        var recentRequests = _repository.GetAll()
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