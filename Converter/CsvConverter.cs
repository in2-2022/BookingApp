using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;

namespace BookingApp.Converter;

public static class CsvConverter
{
    public static int ToInt(string stringValue) =>
        int.TryParse(stringValue, out int result) ? result : -1;

    public static bool ToBool(string stringValue) =>
        bool.TryParse(stringValue, out bool result) && result;

    public static DateTime ToDateTime(string stringValue) =>
        DateTime.TryParseExact(stringValue, "yyyy-MM-ddTHH:mm:ss", null,
            System.Globalization.DateTimeStyles.None, out DateTime result) 
            ? result 
            : DateTime.MinValue;

    public static List<int> ToIntList(string stringValue) =>
        stringValue.Split(',')
            .Select(ToInt)
            .Where(id => id != -1)
            .ToList();

    public static List<KeyPoint> ToKeyPoints(string keyPointsString) =>
        keyPointsString.Split(';')
            .Select(ToKeyPoint)
            .ToList();

    private static KeyPoint ToKeyPoint(string keyPointString)
    {
        var parts = keyPointString.Split('-');
        var name = parts[0];
        var keyPoint = new KeyPoint { Name = name };

        if (parts.Length > 1)
        {
            keyPoint.CheckedVisitorsIds = parts[1]
                .Split(',')
                .Select(ToInt)
                .Where(id => id != -1)
                .ToList();
        }
        return keyPoint;
    }
}
