using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    internal class TourRequestService : ITourRequestRepository
    {
        private readonly ITourRequestRepository _tourRequestRepository;

        public TourRequestService()
        {
            _tourRequestRepository = Injector.CreateInstance<ITourRequestRepository>();
            Check48h();
        }

        public TourRequest GetById(int id)
        {
            return _tourRequestRepository.GetById(id);
        }
        public List<TourRequest> GetAll()
        {
            return _tourRequestRepository.GetAll();
        }

        public List<TourRequest> GetAllApprovable()
        {
            return _tourRequestRepository.GetAllApprovable();
        }

        public List<TourRequest> GetAllByLocation(string location)
        {
            return _tourRequestRepository.GetAllByLocation(location);
        }

        public List<TourRequest> GetAllByLanguage(int language)
        {
            return _tourRequestRepository.GetAllByLanguage(language);
        }

        public List<TourRequest> GetAllByNumberOfTourists(int numberOfTourists)
        {
            return _tourRequestRepository.GetAllByNumberOfTourists(numberOfTourists);
        }

        public List<TourRequest> GetAllByDate(DateTime first, DateTime last)
        {
            return _tourRequestRepository.GetAllByDate(first, last);
        }
        
        public List<TourRequest> GetAllByUserId(int userId)
        {
            return _tourRequestRepository.GetAllByUserId(userId);
        }
        
        public List<int> GetAllDistinctYears()
        {
            var allYears = GetAll().Select(x => x.EarliestDate.Year).ToList();
            allYears.AddRange(GetAll().Select(x => x.LatestDate.Year).ToList());
            var distinctYears = allYears.Distinct().ToList();
            return distinctYears;
        }


        public List<int> GetOverallStatistics()
        {
            var numberOfTours = new List<int>();
            var distinctYears = GetAllDistinctYears();
            for (int i = 0; i < distinctYears.Count; i++)
            {
                numberOfTours.Add(GetAll().FindAll(x => 
                CheckIfContainsYear(x.EarliestDate.Year, x.LatestDate.Year, distinctYears[i])).Count());
            }
            return numberOfTours;
        }

        public bool CheckIfContainsYear(int firstYear, int lastYear, int checkedYear)
        {
            return (checkedYear >= firstYear && checkedYear <= lastYear);
        }

        public List<TourRequest> GetAllByYear(int year)
        {
            return _tourRequestRepository.GetAllByYear(year);
        }

        public List<TourRequest> GetAllInLastYear()
        {
            return _tourRequestRepository.GetAll().FindAll(request => request.EarliestDate >= DateTime.Now.AddYears(-1));
        }

        public List<int> GetAllDistinctMonths(int year)
        {
            var allYearsRequest = GetAllByYear(year);
            var allMonths = allYearsRequest.Select(x => x.EarliestDate.Month).ToList();
            allMonths.AddRange(allYearsRequest.Select(x => x.LatestDate.Month).ToList());
            var distinctMonths = allMonths.Distinct().ToList();
            return distinctMonths;
        }

        public List<int> GetYearStatistics(int year)
        {
            var numberOfTours = new List<int>();
            var distinctMonths = GetAllDistinctMonths(year);
            for (int i = 0; i < distinctMonths.Count; i++)
            {
                numberOfTours.Add(GetAllByYear(year).FindAll(x => 
                CheckIfContainsYear(x.EarliestDate.Month, x.LatestDate.Month,distinctMonths[i])).Count());
            }

            return numberOfTours;
        }

        public List<int> GetDistinctLanguages()
        {
            return _tourRequestRepository.GetAll().Select(request => (int)request.Language).Distinct().ToList();
        }

        public List<string> GetDistinctLocations()
        {
            return _tourRequestRepository.GetAll().Select(request => request.Location.ToString()).Distinct().ToList();
        }

        public int GetMostWantedLanguage()
        {
            var allWantedLanguages = GetDistinctLanguages();

            var languagesOccurences = new Dictionary<int, int>();
            foreach (var language in allWantedLanguages)
                languagesOccurences[language] = 0;

            var allRequests = GetAllInLastYear();

            for (int i = 0; i < allRequests.Count; i++)
                languagesOccurences[(int)allRequests[i].Language] += 1;

            return languagesOccurences.MaxBy(language => language.Value).Key;
        }

        public string GetMostWantedLocation()
        {
            var allWantedLocations = GetDistinctLocations();

            var locationsOccurences = new Dictionary<string, int>();
            foreach (var location in allWantedLocations)
                locationsOccurences[location] = 0;

            var allRequests = GetAllInLastYear();

            for (int i = 0; i < allRequests.Count; i++)
                locationsOccurences[allRequests[i].Location.ToString()] += 1;

            return locationsOccurences.MaxBy(location => location.Value).Key;
        }
        public void Check48h()
        {
            var tourRequests = GetAll();
            foreach (var request in tourRequests)
            {
                if ( request.EarliestDate - DateTime.Now < TimeSpan.FromDays(2) && request.Status == TourRequestStatus.OnHold)
                {
                    Invalidate(request.Id);
                }
            }
        }

        public List<DateTime> GetAllApprovedDates()
        {
            return _tourRequestRepository.GetAllApprovedDates();
        }

        public void Approve(int id)
        {
            _tourRequestRepository.Approve(id);
        }

        public void PutOnHold(int id)
        {
            _tourRequestRepository.PutOnHold(id);
        }

        public void Invalidate(int id)
        {
            _tourRequestRepository.Invalidate(id);
        }

        public TourRequest Save(TourRequest request)
        {
            return _tourRequestRepository.Save(request);
        }

        public int NextId()
        {
            return _tourRequestRepository.NextId();
        }
    }
}
