using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
public class TourRepository
{
    private const string FilePath = "../../../Resources/Data/tours.csv";

    private readonly Serializer<Tour> _serializer;

    private readonly TourTrackingRepository _trackingRepository;

    private List<Tour> _tours;

    public TourRepository()
    {
        _serializer = new Serializer<Tour>();
        _tours = _serializer.FromCSV(FilePath);
        _trackingRepository = new TourTrackingRepository();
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
    public void AddTour(Tour tour)
        {
            tour.Id = 0;
            if (_tours.Count > 0)
                tour.Id = _tours.Last().Id + 1;
            _tours.Add(tour);
            _serializer.ToCSV(FilePath, _tours);
        }
}

}