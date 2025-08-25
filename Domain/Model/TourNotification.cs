using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model;

public class TourNotification : ISerializable
{
    public int Id { get; set; }

    public int TourId { get; set; }

    public List<int> UsersToNotify { get; set; }

    public TourNotification() { }

    public TourNotification(int tourId)
    {
        TourId = tourId;
        UsersToNotify = new List<int>();
    }



    public string[] ToCSV()
    {
        string[] csvValues =
        {
            Id.ToString() ?? "",
            TourId.ToString() ?? "",
            string.Join(",", UsersToNotify) ?? ""
        };

        return csvValues;
    }

    private List<int> ConvertToIntList(string stringValue)
    {
        return stringValue.Split(',')
            .Select(ConvertToInt)
            .Where(id => id != -1)
            .ToList();
    }
    private int ConvertToInt(string stringValue)
    {
        return int.TryParse(stringValue, out int result) ? result : -1;
    }
    public void FromCSV(string[] values)
    {
        Id = Convert.ToInt32(values[0]);
        TourId = Convert.ToInt32(values[1]);
        UsersToNotify = ConvertToIntList(values[2]);
    }
}