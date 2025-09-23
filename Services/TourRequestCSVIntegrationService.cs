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
        public DateTime? AcceptedDate { get; set; }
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

        public TourRequestCsvService(int guideId, string csvData, bool isRawData)
        {
            _guideId = guideId;
            _tourRequests = new List<TourRequestCsvItem>();
            if (isRawData)
            {
                LoadFromRawData(csvData);
            }
            else
            {
                LoadFromCsv(csvData);
            }
        }

        private void LoadSampleData()
        {
            // Hardcoded tour requests data - your 18 tours
            var hardcodedTours = new List<TourRequestCsvItem>
            {
                new TourRequestCsvItem
                {
                    Id = 1, Description = "Explore the ancient ruins", GuideId = 1, Location = "Rome,Italy",
                    TouristIds = new List<int> { 1, 2, 3 }, EarliestDate = new DateTime(2025, 9, 25, 10, 0, 0),
                    LatestDate = new DateTime(2025, 9, 30, 18, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 9, 28, 12, 0, 0), Language = (Language)1
                },
                new TourRequestCsvItem
                {
                    Id = 2, Description = "Discover the art museums", GuideId = 2, Location = "Paris,France",
                    TouristIds = new List<int> { 4, 5, 6 }, EarliestDate = new DateTime(2025, 10, 10, 9, 0, 0),
                    LatestDate = new DateTime(2025, 10, 15, 17, 0, 0), Status = TourRequestStatus.OnHold,
                    AcceptedDate = new DateTime(2025, 10, 12, 14, 0, 0), Language = (Language)2
                },
                new TourRequestCsvItem
                {
                    Id = 3, Description = "Hiking adventure in the Alps", GuideId = 1, Location = "Interlaken,Switzerland",
                    TouristIds = new List<int> { 7, 8, 9 }, EarliestDate = new DateTime(2025, 11, 5, 8, 0, 0),
                    LatestDate = new DateTime(2025, 11, 10, 16, 0, 0), Status = TourRequestStatus.OnHold,
                    AcceptedDate = new DateTime(2025, 11, 8, 10, 0, 0), Language = (Language)3
                },
                new TourRequestCsvItem
                {
                    Id = 4, Description = "Food tasting culinary tour", GuideId = 0, Location = "Florence,Italy",
                    TouristIds = new List<int> { 10, 11, 12 }, EarliestDate = new DateTime(2025, 10, 12, 11, 0, 0),
                    LatestDate = new DateTime(2025, 10, 15, 15, 0, 0), Status = TourRequestStatus.OnHold,
                    AcceptedDate = new DateTime(2025, 10, 13, 13, 0, 0), Language = (Language)4
                },
                new TourRequestCsvItem
                {
                    Id = 5, Description = "Historical landmarks walking tour", GuideId = 1, Location = "London,United Kingdom",
                    TouristIds = new List<int> { 13, 14, 15 }, EarliestDate = new DateTime(2025, 11, 20, 12, 0, 0),
                    LatestDate = new DateTime(2025, 11, 25, 14, 0, 0), Status = TourRequestStatus.OnHold,
                    AcceptedDate = new DateTime(2025, 11, 22, 11, 0, 0), Language = (Language)5
                },
                new TourRequestCsvItem
                {
                    Id = 6, Description = "Beach relaxation and water sports", GuideId = 2, Location = "Maui,Hawaii",
                    TouristIds = new List<int> { 16, 17, 18 }, EarliestDate = new DateTime(2025, 12, 10, 10, 0, 0),
                    LatestDate = new DateTime(2025, 12, 15, 13, 0, 0), Status = TourRequestStatus.OnHold,
                    AcceptedDate = new DateTime(2025, 12, 12, 9, 0, 0), Language = (Language)1
                },
                new TourRequestCsvItem
                {
                    Id = 7, Description = "Cultural experience and temples", GuideId = 1, Location = "Tokyo,Japan",
                    TouristIds = new List<int> { 19, 20, 21 }, EarliestDate = new DateTime(2025, 12, 5, 9, 0, 0),
                    LatestDate = new DateTime(2025, 12, 12, 18, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 12, 8, 10, 0, 0), Language = (Language)2
                },
                new TourRequestCsvItem
                {
                    Id = 8, Description = "Wine tasting in vineyards", GuideId = 2, Location = "Bordeaux,France",
                    TouristIds = new List<int> { 22, 23, 24 }, EarliestDate = new DateTime(2025, 10, 20, 11, 0, 0),
                    LatestDate = new DateTime(2025, 10, 25, 17, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 10, 22, 15, 0, 0), Language = (Language)3
                },
                new TourRequestCsvItem
                {
                    Id = 9, Description = "Mountain climbing expedition", GuideId = 1, Location = "Chamonix,France",
                    TouristIds = new List<int> { 25, 26, 27 }, EarliestDate = new DateTime(2025, 11, 15, 7, 0, 0),
                    LatestDate = new DateTime(2025, 11, 20, 19, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 11, 17, 8, 0, 0), Language = (Language)4
                },
                new TourRequestCsvItem
                {
                    Id = 10, Description = "Desert safari adventure", GuideId = 0, Location = "Dubai,UAE",
                    TouristIds = new List<int> { 28, 29, 30 }, EarliestDate = new DateTime(2025, 12, 1, 14, 0, 0),
                    LatestDate = new DateTime(2025, 12, 6, 20, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 12, 3, 16, 0, 0), Language = (Language)5
                },
                new TourRequestCsvItem
                {
                    Id = 11, Description = "Northern lights photography tour", GuideId = 1, Location = "Reykjavik,Iceland",
                    TouristIds = new List<int> { 31, 32, 33 }, EarliestDate = new DateTime(2025, 1, 10, 18, 0, 0),
                    LatestDate = new DateTime(2025, 1, 15, 22, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 1, 12, 20, 0, 0), Language = (Language)1
                },
                new TourRequestCsvItem
                {
                    Id = 12, Description = "Tropical rainforest exploration", GuideId = 2, Location = "Costa Rica,Central America",
                    TouristIds = new List<int> { 34, 35, 36 }, EarliestDate = new DateTime(2025, 2, 5, 8, 0, 0),
                    LatestDate = new DateTime(2025, 2, 10, 17, 0, 0), Status = TourRequestStatus.Approved,
                    AcceptedDate = new DateTime(2025, 2, 7, 10, 0, 0), Language = (Language)2
                },
                new TourRequestCsvItem
                {
                    Id = 13, Description = "Ancient castle tour", GuideId = 1, Location = "Edinburgh,Scotland",
                    TouristIds = new List<int> { 37, 38, 39 }, EarliestDate = new DateTime(2025, 10, 1, 10, 0, 0),
                    LatestDate = new DateTime(2025, 10, 6, 16, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 10, 3, 12, 0, 0), Language = (Language)3
                },
                new TourRequestCsvItem
                {
                    Id = 14, Description = "Glacier hiking experience", GuideId = 2, Location = "Patagonia,Argentina",
                    TouristIds = new List<int> { 40, 41, 42 }, EarliestDate = new DateTime(2025, 11, 1, 9, 0, 0),
                    LatestDate = new DateTime(2025, 11, 6, 15, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 11, 3, 11, 0, 0), Language = (Language)4
                },
                new TourRequestCsvItem
                {
                    Id = 15, Description = "Archaeological dig experience", GuideId = 1, Location = "Athens,Greece",
                    TouristIds = new List<int> { 43, 44, 45 }, EarliestDate = new DateTime(2025, 9, 15, 8, 0, 0),
                    LatestDate = new DateTime(2025, 9, 20, 17, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 9, 17, 10, 0, 0), Language = (Language)5
                },
                new TourRequestCsvItem
                {
                    Id = 16, Description = "Wildlife safari expedition", GuideId = 0, Location = "Serengeti,Tanzania",
                    TouristIds = new List<int> { 46, 47, 48 }, EarliestDate = new DateTime(2025, 12, 20, 6, 0, 0),
                    LatestDate = new DateTime(2025, 12, 25, 18, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 12, 22, 7, 0, 0), Language = (Language)1
                },
                new TourRequestCsvItem
                {
                    Id = 17, Description = "Scuba diving coral reef tour", GuideId = 2, Location = "Great Barrier Reef,Australia",
                    TouristIds = new List<int> { 49, 50, 51 }, EarliestDate = new DateTime(2025, 1, 20, 8, 0, 0),
                    LatestDate = new DateTime(2025, 1, 25, 16, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 1, 22, 10, 0, 0), Language = (Language)2
                },
                new TourRequestCsvItem
                {
                    Id = 18, Description = "Volcano hiking adventure", GuideId = 1, Location = "Mount Fuji,Japan",
                    TouristIds = new List<int> { 52, 53, 54 }, EarliestDate = new DateTime(2025, 11, 10, 6, 0, 0),
                    LatestDate = new DateTime(2025, 11, 15, 14, 0, 0), Status = TourRequestStatus.Invalid,
                    AcceptedDate = new DateTime(2025, 11, 12, 8, 0, 0), Language = (Language)3
                }
            };

            _tourRequests.AddRange(hardcodedTours);
            System.Diagnostics.Debug.WriteLine($"Loaded {hardcodedTours.Count} hardcoded tour requests");
        }

        private void LoadFromRawData(string csvData)
        {
            try
            {
                var lines = csvData.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                System.Diagnostics.Debug.WriteLine($"Processing raw CSV data with {lines.Length} lines");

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
                    var item = ParseCsvLine(line.Trim());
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

                System.Diagnostics.Debug.WriteLine($"Total tour requests loaded from raw data: {_tourRequests.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading raw CSV data: {ex.Message}");
                throw new Exception($"Error loading raw CSV data: {ex.Message}");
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
                
                if (parts.Length < 10) 
                {
                    System.Diagnostics.Debug.WriteLine($"Insufficient parts in line. Expected 10, got {parts.Length}");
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

                // Parse accepted date (optional)
                DateTime? acceptedDate = null;
                if (!string.IsNullOrEmpty(parts[8].Trim()) && DateTime.TryParse(parts[8].Trim(), out DateTime acceptedDateTime))
                {
                    acceptedDate = acceptedDateTime;
                }

                // Parse language (from the last field)
                if (!int.TryParse(parts[9].Trim(), out int languageInt))
                {
                    System.Diagnostics.Debug.WriteLine($"Could not parse language: {parts[9]}");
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
                    AcceptedDate = acceptedDate,
                    Language = (Language)languageInt
                };

                System.Diagnostics.Debug.WriteLine($"Successfully created tour request: ID={item.Id}, GuideID={item.GuideId}, Location={item.Location}, Status={item.Status}, Language={item.Language}");
                return item;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing CSV line: {line}. Error: {ex.Message}");
                return null;
            }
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
            return allRequests.Select(t => t.EarliestDate.Year.ToString()).Distinct().OrderBy(y => y).ToList();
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

        // Helper method to load data from raw CSV string
        public static TourRequestCsvService CreateFromRawData(int guideId, string csvData)
        {
            return new TourRequestCsvService(guideId, csvData, true);
        }
    }
}