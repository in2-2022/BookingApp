using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    public class RequestStatisticsService
    {
        private readonly TourRequestService _tourRequestService;

        private int id;
        public RequestStatisticsService(int id)
        {
            _tourRequestService = new TourRequestService();
            this.id = id;
        }

        public int CountAll()
        {
            return _tourRequestService.GetAllByUserId(id).Count();
        }
        public int CountAll(string year)
        {
            return _tourRequestService.GetAllByUserId(id).Count(tr => tr.EarliestDate.Year.ToString() == year);
        }
        public int GetAcceptedCount()
        {
            return _tourRequestService.GetAllByUserId(id).Count(tr => tr.Status == TourRequestStatus.Approved);
        }

        public int GetAcceptedCount(string year)
        {
            return _tourRequestService.GetAllByUserId(id).Count(tr => tr.Status == TourRequestStatus.Approved && tr.EarliestDate.Year.ToString() == year);
        }

        public float GetRestPercentage()
        {
            int restCount = CountAll() - GetAcceptedCount();

            return (float)restCount / CountAll();
        }

        public float GetRestPercentage(string year)
        {
            int restCount = CountAll(year) - GetAcceptedCount(year);

            return (float)restCount / CountAll(year);
        }

        public float GetAcceptedPercentage()
        {
            int acceptedCount = GetAcceptedCount();

            return (float)acceptedCount / CountAll();
        }

        public float GetAcceptedPercentage(string year)
        {
            int acceptedCount = GetAcceptedCount(year);

            return (float)acceptedCount / CountAll(year);
        }

        public int GetPeopleOnAccepted()
        {
            int peopleCount = 0;

            var acceptedRequests = _tourRequestService.GetAllByUserId(id).FindAll(tr => tr.Status == TourRequestStatus.Approved);

            foreach( var request in acceptedRequests )
            {
                peopleCount += request.Tourists.Count;
            }

            return peopleCount;
        }

        public int GetPeopleOnAccepted(string year)
        {
            int peopleCount = 0;

            var acceptedRequests = _tourRequestService.GetAllByUserId(id).FindAll(tr => tr.Status == TourRequestStatus.Approved && tr.EarliestDate.Year.ToString() == year);

            foreach (var request in acceptedRequests)
            {
                peopleCount += request.Tourists.Count;
            }

            return peopleCount;
        }

        public float GetAveragePeopleCountOnAccepted()
        {
            int countAccepted = GetAcceptedCount();
            int peopleSum = GetPeopleOnAccepted();

            if (countAccepted == 0) return 0;
            return (float)peopleSum/ countAccepted;
        }

        public float GetAveragePeopleCountOnAccepted(string year)
        {
            int countAccepted = GetAcceptedCount(year);
            int peopleSum = GetPeopleOnAccepted(year);

            if (countAccepted == 0) return 0;
            return (float)peopleSum / countAccepted;
        }

        public Dictionary<Language, int> GetLanguageCounts()
        {
            var allRequests = _tourRequestService.GetAllByUserId(id);
            return allRequests
                .GroupBy(tr => tr.Language)
                .ToDictionary(group => group.Key, group => group.Count());
        }

        public Dictionary<string, int> GetLocationCounts()
        {
            var allRequests = _tourRequestService.GetAllByUserId(id);
            return allRequests
                .GroupBy(tr => tr.Location.FullLocation)
                .ToDictionary(group => group.Key, group => group.Count());
        }

        public List<string> GetYears()
        {
            var allRequests = _tourRequestService.GetAllByUserId(id);
            return allRequests.Select(t => t.EarliestDate.Year.ToString()).ToList();
        }


        public Dictionary<string, int> GetYearlyRequestCountsByLocation(string location)
        {
            var allRequests = _tourRequestService.GetAllByUserId(id)
                .Where(tr => tr.Location.FullLocation == location);

            return allRequests
                .GroupBy(tr => tr.EarliestDate.Year.ToString())
                .ToDictionary(group => group.Key, group => group.Count())
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }


        public Dictionary<string, int> GetMonthlyRequestCountsByLocation(string location, string year)
        {
            var allRequests = _tourRequestService.GetAllByUserId(id)
                .Where(tr => tr.Location.FullLocation == location && 
                            tr.EarliestDate.Year.ToString() == year);

            // Initialize all months with 0 count
            var monthlyData = new Dictionary<string, int>
            {
                ["Jan"] = 0, ["Feb"] = 0, ["Mar"] = 0, ["Apr"] = 0,
                ["May"] = 0, ["Jun"] = 0, ["Jul"] = 0, ["Aug"] = 0,
                ["Sep"] = 0, ["Oct"] = 0, ["Nov"] = 0, ["Dec"] = 0
            };

            // Fill in actual counts
            var requestsByMonth = allRequests
                .GroupBy(tr => tr.EarliestDate.Month)
                .ToDictionary(group => group.Key, group => group.Count());

            string[] monthNames = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", 
                                   "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            foreach (var monthGroup in requestsByMonth)
            {
                monthlyData[monthNames[monthGroup.Key]] = monthGroup.Value;
            }

            return monthlyData;
        }

        public Dictionary<string, int> GetYearlyRequestCountsByLanguage(Language language)
        {
            var allRequests = _tourRequestService.GetAllByUserId(id)
                .Where(tr => tr.Language == language);

            return allRequests
                .GroupBy(tr => tr.EarliestDate.Year.ToString())
                .ToDictionary(group => group.Key, group => group.Count())
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }


        public Dictionary<string, int> GetMonthlyRequestCountsByLanguage(Language language, string year)
        {
            var allRequests = _tourRequestService.GetAllByUserId(id)
                .Where(tr => tr.Language == language && 
                            tr.EarliestDate.Year.ToString() == year);

            // Initialize all months with 0 count
            var monthlyData = new Dictionary<string, int>
            {
                ["Jan"] = 0, ["Feb"] = 0, ["Mar"] = 0, ["Apr"] = 0,
                ["May"] = 0, ["Jun"] = 0, ["Jul"] = 0, ["Aug"] = 0,
                ["Sep"] = 0, ["Oct"] = 0, ["Nov"] = 0, ["Dec"] = 0
            };

            // Fill in actual counts
            var requestsByMonth = allRequests
                .GroupBy(tr => tr.EarliestDate.Month)
                .ToDictionary(group => group.Key, group => group.Count());

            string[] monthNames = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", 
                                   "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            foreach (var monthGroup in requestsByMonth)
            {
                monthlyData[monthNames[monthGroup.Key]] = monthGroup.Value;
            }

            return monthlyData;
        }


        public int GetRequestCountByLocation(string location)
        {
            return _tourRequestService.GetAllByUserId(id)
                .Count(tr => tr.Location.FullLocation == location);
        }


        public int GetRequestCountByLanguage(Language language)
        {
            return _tourRequestService.GetAllByUserId(id)
                .Count(tr => tr.Language == language);
        }


        public int GetRequestCountByLocationAndYear(string location, string year)
        {
            return _tourRequestService.GetAllByUserId(id)
                .Count(tr => tr.Location.FullLocation == location && 
                            tr.EarliestDate.Year.ToString() == year);
        }


        
        public int GetRequestCountByLanguageAndYear(Language language, string year)
        {
            return _tourRequestService.GetAllByUserId(id)
                .Count(tr => tr.Language == language && 
                            tr.EarliestDate.Year.ToString() == year);
        }
    }
}