using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model;

public class KeyPoint
	{
		public string Name { get; set; }
		public List<int> CheckedVisitorsIds { get; set; }

		public KeyPoint()
		{
			CheckedVisitorsIds = new List<int>();
		}
    
		public KeyPoint(string Name)
		{
			this.Name = Name;
			CheckedVisitorsIds = new List<int>();
		}

		public override string ToString()
		{
			string csvValue = Name;
			return csvValue;
		}

		public void ImportVisitors(string[] csvValue)
		{
			foreach (string visitor in csvValue)
			{
				CheckedVisitorsIds.Add(int.Parse(visitor));
			}
		}
	}

	public class TourRealization : ISerializable
	{
		public int Id { get; set; }
		public int TourId { get; set; }
		public int MaxVisitorCount { get; set; }
		public bool IsActive { get; set; }
		public List<KeyPoint> KeyPoints { get; set; }
		public string CurrentKeyPointName { get; set; }
		public DateTime StartDateTime { get; set; }
		public List<int> StartVisitorsIds { get; set; }
        public int AvailableSpots { get; set; }

		public TourRealization()
		{
			StartVisitorsIds = new List<int>();
		}

		public int GetStartVisitorCount()
		{
			return StartVisitorsIds.Count;
		}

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
				string.Join(",", StartVisitorsIds)
  		};
      
			  return csvValues;
		}
        public TourRealization(int tourId, int maxVisitorCount, bool isActive, List<KeyPoint> keyPoints, string currentKeyPointName, DateTime startDateTime)
        {
            TourId = tourId;
            MaxVisitorCount = maxVisitorCount;
            IsActive = isActive;
            KeyPoints = keyPoints;
            CurrentKeyPointName = currentKeyPointName;
            StartDateTime = startDateTime;
			StartVisitorsIds = new List<int>();
        }

        public string KeyPointsToString => string.Join(",", KeyPoints);

        public string KeyPointsToDisplay => string.Join(", ", KeyPoints.Select(kp => kp.Name));

        public string DisplayInformation
        {
            get { return $"{KeyPointsToDisplay} on {StartDateTime:yyyy-MM-dd}"; }
        }



        public string KeyPointsToCSV()
		{
			if (checkKeyPointsVisitors())
				return string.Join(";", KeyPoints.Select(kp =>
						$"{kp.Name}-{string.Join(",", kp.CheckedVisitorsIds)}"));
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
            var name = parts[0];
            var keyPoint = new KeyPoint { Name = name };

            if (parts.Length > 1)
            {
                keyPoint.CheckedVisitorsIds = parts[1].Split(',')
                                                     .Select(id => ConvertToInt(id))
                                                     .Where(id => id != -1) 
                                                     .ToList();
            }

            return keyPoint;
        }


    }