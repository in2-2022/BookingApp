using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class TourRepository
{
    private const string FilePath = "tours.csv";
    private List<Tour> _tours = new List<Tour>();

    
    private int _nextId = 1;

    public TourRepository()
    {
    }

    public List<Tour> GetAll()
    {
        return _tours;
    }
    public List<Location> GetLocations()
    {
        List<Location> locations = new List<Location>();

        List<Tour> allTours = GetAll();

        foreach (Tour tour in allTours)
        {
            if (!locations.Contains(tour.Location))
            {
                locations.Add(tour.Location);
            }
        }

        return locations;
    }
    public void Add(Tour tour)
    {
        tour.Id = _nextId++;
        _tours.Add(tour);
        Save();
    }

    private void Save()
    {
        var lines = new List<string>();
        foreach (var tour in _tours)
        {
            lines.Add(string.Join("|", tour.ToCSV()));
        }

        File.WriteAllLines(FilePath, lines);
    }
}