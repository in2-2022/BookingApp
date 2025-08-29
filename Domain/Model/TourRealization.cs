using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Converter;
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

    public int GetStartVisitorCount() => StartVisitorsIds.Count;

    public override string ToString()
    {
        return $"Tour ID: {TourId}, Number of visitors: {StartVisitorsIds.Count}";
    }

    public string[] ToCSV()
    {
        return new[]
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
    }

    public void FromCSV(string[] csvValues)
    {
        Id = CsvConverter.ToInt(csvValues[0]);
        TourId = CsvConverter.ToInt(csvValues[1]);
        MaxVisitorCount = CsvConverter.ToInt(csvValues[2]);
        IsActive = CsvConverter.ToBool(csvValues[3]);
        KeyPoints = CsvConverter.ToKeyPoints(csvValues[4]);
        CurrentKeyPointName = csvValues[5];
        StartDateTime = CsvConverter.ToDateTime(csvValues[6]);
        StartVisitorsIds = CsvConverter.ToIntList(csvValues[7]);
    }

    public string KeyPointsToString => string.Join(",", KeyPoints);

    public string KeyPointsToDisplay => string.Join(", ", KeyPoints.Select(kp => kp.Name));

    public string DisplayInformation => $"{KeyPointsToDisplay} on {StartDateTime:yyyy-MM-dd}";

    public string KeyPointsToCSV()
    {
        if (CheckKeyPointsVisitors())
            return string.Join(";", KeyPoints.Select(kp =>
                $"{kp.Name}-{string.Join(",", kp.CheckedVisitorsIds)}"));
        else
            return KeyPointsToString;
    }

    public bool CheckKeyPointsVisitors()
    {
        return KeyPoints.Any(kp => kp.CheckedVisitorsIds.Count > 0);
    }
}
