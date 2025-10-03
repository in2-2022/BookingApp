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