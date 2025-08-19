using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class KeyPoint
    {
        public KeyPoint()
        {
            CheckedVisitorsIds = new List<int>();
        }
        public KeyPoint(string keyPointName, List<int> checkedVisitorsIds)
        {
            KeyPointName = keyPointName;
            CheckedVisitorsIds = checkedVisitorsIds;
        }

        public KeyPoint(string keyPointName)
        {
            KeyPointName = keyPointName;
        }
        
        public override string ToString()
        {
            string csvValue = KeyPointName;
            return csvValue;
        }        

        public string KeyPointName { get; set; }
        public List<int> CheckedVisitorsIds { get; set; } = new List<int>();

    }


    public class TourTracking : Serializer.ISerializable
    {

        public TourTracking(int tourId, int maxVisitorCount, bool isActive, List<KeyPoint> keyPoints, string currentKeyPointName, DateTime startDateTime, List<int> startVisitorsIds)
        {
            TourId = tourId;
            MaxVisitorCount = maxVisitorCount;
            IsActive = isActive;
            KeyPoints = keyPoints;
            CurrentKeyPointName = currentKeyPointName;
            StartDateTime = startDateTime;
            StartVisitorsIds = startVisitorsIds;
        }
        
        public TourTracking(int tourId, int maxVisitorCount, bool isActive, List<KeyPoint> keyPoints, string currentKeyPointName, DateTime startDateTime)
        {
           TourId = tourId;
           MaxVisitorCount = maxVisitorCount;
           IsActive = isActive;
           KeyPoints = keyPoints;
           CurrentKeyPointName = currentKeyPointName;
           StartDateTime = startDateTime;
        }

        public TourTracking()
        {
            StartVisitorsIds = new List<int>();
        }
        public int GetStartVisitorCount()
		{
			return StartVisitorsIds.Count;
		}
        public int Id { get; set; }
        public int TourId { get; set; }
        public int MaxVisitorCount { get; set; }
        public bool IsActive { get; set; }
        public List<KeyPoint> KeyPoints { get; set; }
        public string CurrentKeyPointName { get; set; }
        public DateTime StartDateTime { get; set; }
        public List<int> StartVisitorsIds { get; set; }
        public int AvabileSpots { get; set; }

        public override string ToString()
        {
            var keyPointsString = KeyPoints != null ? string.Join("; ", KeyPoints.Select(kp => kp.ToString())) : "No key points";
            return $"Tour ID: {TourId}, Number of visitors: {StartVisitorsIds.Count}";
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                TourId.ToString(),
                MaxVisitorCount.ToString(),
                IsActive.ToString(),
                KeyPointsToCSV(),
                CurrentKeyPointName ?? "",
                StartDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                string.Join(",", StartVisitorsIds ?? new List<int>())
          };

            return csvValues;
        }
        public string KeyPointsToString => string.Join(",", KeyPoints);

        public string KeyPointsToCSV()
        {
            if (checkKeyPointsVisitors())
                return string.Join(";", KeyPoints.Select(kp =>
                        $"{kp.KeyPointName}-{string.Join(",", kp.CheckedVisitorsIds)}"));
            else
                return KeyPointsToString;
        }

        public bool checkKeyPointsVisitors()
        {
            foreach (KeyPoint keyPoint in KeyPoints)
                if (keyPoint.CheckedVisitorsIds.Count > 0)
                    return true;
            return false;
        }

        private int ConvertToInt(string stringValue)
        {
            return int.TryParse(stringValue, out int result) ? result : -1;
        }

        private bool ConvertToBool(string stringValue)
        {
            return bool.TryParse(stringValue, out bool result) && result;
        }

        private DateTime ConvertToDateTime(string stringValue)
        {
            return DateTime.TryParseExact(stringValue, "yyyy-MM-ddTHH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime result) ? result : DateTime.MinValue;
        }


        private List<int> ConvertToIntList(string stringValue)
        {
            return stringValue.Split(',')
                              .Select(ConvertToInt)
                              .Where(id => id != -1)
                              .ToList();
        }

        private List<KeyPoint> ConvertToKeyPoints(string keyPointsString)
        {
            return keyPointsString.Split(';')
                                  .Select(ConvertToKeyPoint)
                                  .ToList();
        }

        private KeyPoint ConvertToKeyPoint(string keyPointString)
        {
            var parts = keyPointString.Split('-');
            var keypointname = parts[0];
            var keyPoint = new KeyPoint { KeyPointName = keypointname };
            keyPoint.CheckedVisitorsIds = new List<int>(); 
            if (parts.Length > 1)
            {
                keyPoint.CheckedVisitorsIds = parts[1].Split(',')
                                                     .Select(id => ConvertToInt(id))
                                                     .Where(id => id != -1)
                                                     .ToList();
            }

            return keyPoint;
        }
        public void FromCSV(string[] csvValues)
        {
            Id = ConvertToInt(csvValues[0]);
            TourId = ConvertToInt(csvValues[1]);
            MaxVisitorCount = ConvertToInt(csvValues[2]);
            IsActive = ConvertToBool(csvValues[3]);
            KeyPoints = ConvertToKeyPoints(csvValues[4]);
            CurrentKeyPointName = csvValues[5];
            StartDateTime = ConvertToDateTime(csvValues[6]);
            StartVisitorsIds = ConvertToIntList(csvValues[7]);
        }

    }
}

