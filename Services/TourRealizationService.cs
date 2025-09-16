using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.Services;

public class TourRealizationService
{
    //private readonly TourRealizationRepository _tourRealizationRepository;
    private readonly ITourRealizationRepository _tourRealizationRepository;
    private readonly ITourRepository _tourRepository;
    public TourRealizationService()
    {
       // _tourRealizationRepository = new TourRealizationRepository();
       _tourRealizationRepository = Injector.CreateInstance<ITourRealizationRepository>();
       _tourRepository = Injector.CreateInstance<ITourRepository>();
    }

    public List<TourRealization> GetActiveToursForTourist(int touristId)
    {
        List<TourRealization> allTours = _tourRealizationRepository.GetAll();

        return allTours
            .Where(t => t.IsActive && t.StartVisitorsIds.Contains(touristId))
            .ToList();
    }

    public string GetCurrentKeyPointName(TourRealization tourRealization)
    {
        if (!string.IsNullOrEmpty(tourRealization.CurrentKeyPointName))
            return tourRealization.CurrentKeyPointName;

        return "Not reached yet";
    }
    
    public List<int> GetPresentVisitors(TourRealization tour)
    {
        return tour.KeyPoints
            .SelectMany(kp => kp.CheckedVisitorsIds)
            .Distinct()
            .ToList();
    }
    
    public string GetTourName(TourRealization tour)
    {
        var tourRepo = new TourRepository();
        var tourEntity = tourRepo.GetById(tour.TourId);
        return tourEntity?.Name ?? "Unknown Tour";
    }
    
    public Tour GetTour(TourRealization tourRealization)
    {
        var tourRepo = new TourRepository();
        return tourRepo.GetById(tourRealization.TourId);
    }
    
    public void UpdateTourRealization(TourRealization tourRealization)
    {
        // Dohvati sve realizacije
        var allTours = _tourRealizationRepository.GetAll();

        // Pronađi postojeću po Id
        var existing = allTours.FirstOrDefault(t => t.Id == tourRealization.Id);
        if (existing != null)
        {
            // Zameni staru verziju sa novom
            var index = allTours.IndexOf(existing);
            allTours[index] = tourRealization;

            // Sačuvaj sve nazad u repozitorijum
            _tourRealizationRepository.SaveAll(allTours);
        }
        else
        {
            // Ako ne postoji, dodaj novu i sačuvaj
            allTours.Add(tourRealization);
            _tourRealizationRepository.SaveAll(allTours);
        }
    }

}