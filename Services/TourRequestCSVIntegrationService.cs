using BookingApp.Model;
using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace BookingApp.Services
{
    public class TourRequestCsvItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int GuideId { get; set; }
        public string Location { get; set; }
        public List<int> TouristIds { get; set; }
        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }
        public TourRequestStatus Status { get; set; }
        public Language Language { get; set; }
        
        // Derived properties for statistics
        public string Year => EarliestDate.Year.ToString();
        public string Month => EarliestDate.ToString("MMM", CultureInfo.InvariantCulture);
        public int TouristCount => TouristIds?.Count ?? 0;
        public string FullLocation => Location; // Assuming location is already in "City,Country" format
    }

    public class TourRequestCsvService
    {
        private List<TourRequestCsvItem> _tourRequests;
        private int _guideId;

        public TourRequestCsvService(int guideId)
        {
            _guideId = guideId;
            _tourRequests = new List<TourRequestCsvItem>();
            LoadSampleData(); // Load sample data for testing
        }

        public TourRequestCsvService(int guideId, string csvFilePath)
        {
            _guideId = guideId;
            _tourRequests = new List<TourRequestCsvItem>();
            LoadFromCsv(csvFilePath);
        }

        private void LoadSampleData()
        {
            // Sample tour request data based on your CSV structure
            var sampleData = new List<string>
            {
                "1|Ancient Rome exploration tour|1|Rome,Italy|1,2,3|2025-09-25T10:00:00|2025-09-30T18:00:00|1|English",
                "2|Art museum discovery|2|Paris,France|4,5,6|2025-10-10T09:00:00|2025-10-15T17:00:00|1|French", 
                "3|Swiss hiking adventure|1|Interlaken,Switzerland|7,8,9|2025-11-05T08:00:00|2025-11-10T16:00:00|0|German",
                "4|Italian food tasting|1|Florence,Italy|10,11,12|2025-10-12T11:00:00|2025-10-15T15:00:00|1|Italian",
                "5|London historical tour|3|London,United Kingdom|13,14,15|2025-11-20T12:00:00|2025-11-25T14:00:00|2|English",
                "6|Hawaiian beach tour|2|Maui,Hawaii|16,17,18|2025-12-10T10:00:00|2025-12-15T13:00:00|0|English",
                "7|Tokyo cultural experience|1|Tokyo,Japan|19,20,21|2025-12-10T09:00:00|2025-12-12T18:00:00|1|Japanese",
                "8|Barcelona architecture tour|1|Barcelona,Spain|22,23|2024-08-15T10:00:00|2024-08-20T17:00:00|1|Spanish",
                "9|Amsterdam canal cruise|2|Amsterdam,Netherlands|24,25,26,27|2024-09-12T14:00:00|2024-09-15T16:00:00|0|Dutch",
                "10|Prague historical walk|1|Prague,Czech Republic|28,29,30|2024-10-05T11:00:00|2024-10-08T15:00:00|2|Czech"
            };

            foreach (var line in sampleData)
            {
                var item = ParseCsvLine(line);
                if (item != null)
                {
                    _tourRequests.Add(item);
                }
            }
        }

        private void LoadFromCsv(string csvFilePath)
        {
            try
            {
                if (!File.Exists(csvFilePath))
                {
                    throw new FileNotFoundException($"CSV file not found: {csvFilePath}");
                }

                var lines = File.ReadAllLines(csvFilePath);
                System.Diagnostics.Debug.WriteLine($"Reading CSV file: {csvFilePath}");
                System.Diagnostics.Debug.WriteLine($"Total lines in file: {lines.Length}");

                int lineNumber = 0;
                foreach (var line in lines)
                {
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        System.Diagnostics.Debug.WriteLine($"Skipping empty line {lineNumber}");
                        continue;
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"Processing line {lineNumber}: {line}");
                    var item = ParseCsvLine(line);
                    if (item != null)
                    {
                        _tourRequests.Add(item);
                        System.Diagnostics.Debug.WriteLine($"Successfully parsed tour request {item.Id}: {item.Description}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to parse line {lineNumber}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Total tour requests loaded: {_tourRequests.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading CSV file: {ex.Message}");
                throw new Exception($"Error loading CSV file: {ex.Message}");
            }
        }

        private TourRequestCsvItem ParseCsvLine(string line)
        {
            try
            {
                var parts = line.Split('|');
                System.Diagnostics.Debug.WriteLine($"Line split into {parts.Length} parts: [{string.Join("] [", parts)}]");
                
                if (parts.Length < 9) 
                {
                    System.Diagnostics.Debug.WriteLine($"Insufficient parts in line. Expected 9, got {parts.Length}");
                    return null;
                }

                // Parse tourist IDs
                var touristIdsStr = parts[4].Trim().Split(',');
                var touristIds = new List<int>();
                foreach (var idStr in touristIdsStr)
                {
                    if (int.TryParse(idStr.Trim(), out int id))
                        touristIds.Add(id);
                }

                // Parse dates
                if (!DateTime.TryParse(parts[5].Trim(), out DateTime earliestDate))
                {
                    System.Diagnostics.Debug.WriteLine($"Could not parse earliest date: {parts[5]}");
                    return null;
                }

                if (!DateTime.TryParse(parts[6].Trim(), out DateTime latestDate))
                {
                    System.Diagnostics.Debug.WriteLine($"Could not parse latest date: {parts[6]}");
                    return null;
                }

                // Parse status
                if (!int.TryParse(parts[7].Trim(), out int statusInt))
                {
                    System.Diagnostics.Debug.WriteLine($"Could not parse status: {parts[7]}");
                    return null;
                }

                var item = new TourRequestCsvItem
                {
                    Id = int.Parse(parts[0].Trim()),
                    Description = parts[1].Trim(),
                    GuideId = int.Parse(parts[2].Trim()),
                    Location = parts[3].Trim(),
                    TouristIds = touristIds,
                    EarliestDate = earliestDate,
                    LatestDate = latestDate,
                    Status = (TourRequestStatus)statusInt,
                    Language = ParseLanguage(parts[8].Trim())
                };

                System.Diagnostics.Debug.WriteLine($"Successfully created tour request: ID={item.Id}, GuideID={item.GuideId}, Location={item.Location}, Status={item.Status}");
                return item;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing CSV line: {line}. Error: {ex.Message}");
                return null;
            }
        }

        private Language ParseLanguage(string languageStr)
        {
            if (Enum.TryParse<Language>(languageStr, true, out Language result))
                return result;
            
            // Fallback mapping for common language names
            return languageStr.ToLower() switch
            {
                "english" => Language.English,
                "french" => Language.French,
                "german" => Language.German,
                "italian" => Language.Italian,
                "spanish" => Language.Spanish,
                "dutch" => Language.Any,
                "japanese" => Language.Any,
                "czech" => Language.Any,
                _ => Language.English // Default fallback
            };
        }

        // Methods that mirror your existing RequestStatisticsService
        public List<TourRequestCsvItem> GetAllByUserId(int userId)
        {
            var result = _tourRequests.Where(tr => tr.GuideId == userId).ToList();
            System.Diagnostics.Debug.WriteLine($"GetAllByUserId({userId}): Found {result.Count} requests out of {_tourRequests.Count} total requests");
            return result;
        }

        public int CountAll()
        {
            return GetAllByUserId(_guideId).Count;
        }

        public int CountAll(string year)
        {
            return GetAllByUserId(_guideId).Count(tr => tr.EarliestDate.Year.ToString() == year);
        }

        public int GetAcceptedCount()
        {
            return GetAllByUserId(_guideId).Count(tr => tr.Status == TourRequestStatus.Approved);
        }

        public int GetAcceptedCount(string year)
        {
            return GetAllByUserId(_guideId).Count(tr => tr.Status == TourRequestStatus.Approved && tr.EarliestDate.Year.ToString() == year);
        }

        public float GetRestPercentage()
        {
            int restCount = CountAll() - GetAcceptedCount();
            int total = CountAll();
            return total == 0 ? 0 : (float)restCount / total;
        }

        public float GetRestPercentage(string year)
        {
            int restCount = CountAll(year) - GetAcceptedCount(year);
            int total = CountAll(year);
            return total == 0 ? 0 : (float)restCount / total;
        }

        public float GetAcceptedPercentage()
        {
            int acceptedCount = GetAcceptedCount();
            int total = CountAll();
            return total == 0 ? 0 : (float)acceptedCount / total;
        }

        public float GetAcceptedPercentage(string year)
        {
            int acceptedCount = GetAcceptedCount(year);
            int total = CountAll(year);
            return total == 0 ? 0 : (float)acceptedCount / total;
        }

        public int GetPeopleOnAccepted()
        {
            var acceptedRequests = GetAllByUserId(_guideId).Where(tr => tr.Status == TourRequestStatus.Approved);
            return acceptedRequests.Sum(request => request.TouristCount);
        }

        public int GetPeopleOnAccepted(string year)
        {
            var acceptedRequests = GetAllByUserId(_guideId)
                .Where(tr => tr.Status == TourRequestStatus.Approved && tr.EarliestDate.Year.ToString() == year);
            return acceptedRequests.Sum(request => request.TouristCount);
        }

        public float GetAveragePeopleCountOnAccepted()
        {
            int countAccepted = GetAcceptedCount();
            int peopleSum = GetPeopleOnAccepted();
            return countAccepted == 0 ? 0 : (float)peopleSum / countAccepted;
        }

        public float GetAveragePeopleCountOnAccepted(string year)
        {
            int countAccepted = GetAcceptedCount(year);
            int peopleSum = GetPeopleOnAccepted(year);
            return countAccepted == 0 ? 0 : (float)peopleSum / countAccepted;
        }

        public Dictionary<Language, int> GetLanguageCounts()
        {
            var allRequests = GetAllByUserId(_guideId);
            return allRequests
                .GroupBy(tr => tr.Language)
                .ToDictionary(group => group.Key, group => group.Count());
        }

        public Dictionary<string, int> GetLocationCounts()
        {
            var allRequests = GetAllByUserId(_guideId);
            return allRequests
                .GroupBy(tr => tr.FullLocation)
                .ToDictionary(group => group.Key, group => group.Count());
        }

        public List<string> GetYears()
        {
            var allRequests = GetAllByUserId(_guideId);
            return allRequests.Select(t => t.EarliestDate.Year.ToString()).ToList();
        }

        public Dictionary<string, int> GetYearlyRequestCountsByLocation(string location)
        {
            var allRequests = GetAllByUserId(_guideId)
                .Where(tr => tr.FullLocation == location);

            return allRequests
                .GroupBy(tr => tr.EarliestDate.Year.ToString())
                .ToDictionary(group => group.Key, group => group.Count())
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        public Dictionary<string, int> GetMonthlyRequestCountsByLocation(string location, string year)
        {
            var allRequests = GetAllByUserId(_guideId)
                .Where(tr => tr.FullLocation == location && 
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
            var allRequests = GetAllByUserId(_guideId)
                .Where(tr => tr.Language == language);

            return allRequests
                .GroupBy(tr => tr.EarliestDate.Year.ToString())
                .ToDictionary(group => group.Key, group => group.Count())
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        public Dictionary<string, int> GetMonthlyRequestCountsByLanguage(Language language, string year)
        {
            var allRequests = GetAllByUserId(_guideId)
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
            return GetAllByUserId(_guideId)
                .Count(tr => tr.FullLocation == location);
        }

        public int GetRequestCountByLanguage(Language language)
        {
            return GetAllByUserId(_guideId)
                .Count(tr => tr.Language == language);
        }

        public int GetRequestCountByLocationAndYear(string location, string year)
        {
            return GetAllByUserId(_guideId)
                .Count(tr => tr.FullLocation == location && 
                            tr.EarliestDate.Year.ToString() == year);
        }

        public int GetRequestCountByLanguageAndYear(Language language, string year)
        {
            return GetAllByUserId(_guideId)
                .Count(tr => tr.Language == language && 
                            tr.EarliestDate.Year.ToString() == year);
        }
    }
}